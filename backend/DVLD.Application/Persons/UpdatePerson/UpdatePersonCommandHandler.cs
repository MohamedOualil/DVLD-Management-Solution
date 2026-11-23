using DVLD.Application.Abstractions;
using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;
using DVLD.Contracts.Enums;
using DVLD.Domain.Common;
using DVLD.Domain.Entities;
using DVLD.Domain.Interfaces;
using DVLD.Domain.ValueObjects;
using Microsoft.Extensions.Logging;

namespace DVLD.Application.Persons.UpdatePerson
{
    internal sealed class UpdatePersonCommandHandler : ICommandHandler<UpdatePersonCommand>
    {
        private readonly IValidate<UpdatePersonCommand> _validator;
        private readonly IPersonRepository _personRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IFileStorageService _fileStorageService;
        private readonly ILogger<UpdatePersonCommandHandler> _logger;

        public UpdatePersonCommandHandler(
            IValidate<UpdatePersonCommand> validator,
            IPersonRepository personRepository,
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IFileStorageService fileStorageService,
            ILogger<UpdatePersonCommandHandler> logger)
        {
            _personRepository = personRepository;
            _validator = validator;
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _fileStorageService = fileStorageService;
            _logger = logger;
        }

        public async Task<Result> Handle(UpdatePersonCommand request, CancellationToken cancellationToken)
        {
            var validationResult = _validator.Validate(request);
            if (validationResult.IsFailure)
                return Result.Failure(validationResult.Errors);

            Person? person = await _personRepository.GetByIdAsync(request.Id, cancellationToken);
            if (person is null)
                return Result.Failure(DomainErrors.erPerson.NotFound);

            if (!await _personRepository.CountryExistsAsync(request.NationalityCountry, cancellationToken))
                return Result.Failure(DomainErrors.erCountry.NotFound);

            var email = new Email(request.Email);
            if (email.Value is not null &&
                await _personRepository.EmailExistsAsync(email.Value, person.Id, cancellationToken))
            {
                return Result.Failure(DomainErrors.erPerson.EmailAlreadyExists);
            }

            string? uploadedBlobKey = null;
            if (request.Photo is not null)
            {
                if (request.Photo.Length <= 0 || request.Photo.Content is null)
                    return Result.Failure(DomainErrors.erFile.EmptyFile);

                if (request.Photo.Length > ImageFileValidation.MaxFileSizeBytes)
                    return Result.Failure(DomainErrors.erFile.FileTooLarge);

                if (!ImageFileValidation.TryDetectImageFormat(
                        request.Photo.Content,
                        out string extension,
                        out string contentType))
                {
                    return Result.Failure(DomainErrors.erFile.UnsupportedFileType);
                }

                try
                {
                    request.Photo.Content.Position = 0;
                    uploadedBlobKey = await _fileStorageService.UploadAsync(
                        request.Photo.Content,
                        ImageFileValidation.PersonsFolder,
                        extension,
                        contentType,
                        cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to upload person image to storage.");
                    return Result.Failure(DomainErrors.erFile.UploadFailed);
                }
            }

            var oldData = new
            {
                FullName = person.FullName.GetFullName(),
                person.DateOfBirth,
                Gender = person.Gender.ToString(),
                person.NationalityCountryId,
                Phone = person.Phone.PhoneNumber,
                Email = person.Email?.Value,
                person.Address.Street,
                person.Address.City,
                person.Address.State,
                person.Address.ZipCode,
                person.ImagePath
            };

            var address = new Address(
                request.Street,
                request.City,
                request.State,
                request.ZipCode);

            var fullName = new FullName(
                request.FirstName,
                request.SecondName,
                request.ThirdName,
                request.LastName);

            string? previousImagePath = person.ImagePath;
            string? nextImagePath = uploadedBlobKey is not null
                ? uploadedBlobKey
                : (request.RemovePhoto ? null : previousImagePath);

            person.Update(
                fullName,
                request.NationalityCountry,
                request.DateOfBirth,
                (Gender)request.Gender,
                address,
                new Phone(request.Phone),
                email.Value is null ? null : email,
                nextImagePath);

            try
            {
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to save updated person data to the database.");

                if (!string.IsNullOrWhiteSpace(uploadedBlobKey))
                {
                    try
                    {
                        await _fileStorageService.DeleteAsync(uploadedBlobKey, CancellationToken.None);
                    }
                    catch (Exception deleteEx)
                    {
                        _logger.LogWarning(
                            deleteEx,
                            "Failed to delete uploaded blob {BlobKey} after database failure.",
                            uploadedBlobKey);
                    }
                }

                return Result.Failure(DomainErrors.erPerson.SaveFailed);
            }

            if (!string.IsNullOrWhiteSpace(previousImagePath) &&
                !string.Equals(previousImagePath.Trim(), nextImagePath, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    await _fileStorageService.DeleteAsync(previousImagePath.Trim(), CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Failed to delete previous blob {BlobKey} after updating person {PersonId}.",
                        previousImagePath,
                        person.Id);
                }
            }

            var newData = new
            {
                FullName = person.FullName.GetFullName(),
                person.DateOfBirth,
                Gender = person.Gender.ToString(),
                person.NationalityCountryId,
                Phone = person.Phone.PhoneNumber,
                Email = person.Email?.Value,
                person.Address.Street,
                person.Address.City,
                person.Address.State,
                person.Address.ZipCode,
                person.ImagePath
            };

            await _auditService.LogActionAsync(
                action: "Update",
                entityName: "Person",
                entityId: person.Id.ToString(),
                oldValues: oldData,
                newValues: newData,
                isSuccess: true);

            return Result.Success();
        }
    }
}
