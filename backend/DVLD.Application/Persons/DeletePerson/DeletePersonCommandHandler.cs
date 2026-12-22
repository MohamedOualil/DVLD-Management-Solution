using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;
using DVLD.Domain.Common;
using DVLD.Domain.Entities;
using DVLD.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DVLD.Application.Persons.DeletePerson
{
    internal sealed class DeletePersonCommandHandler : ICommandHandler<DeletePersonCommand>
    {
        private readonly IPersonRepository _personRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuditService _auditService;
        private readonly IFileStorageService _fileStorageService;
        private readonly ILogger<DeletePersonCommandHandler> _logger;

        public DeletePersonCommandHandler(
            IPersonRepository personRepository,
            IUnitOfWork unitOfWork,
            IAuditService auditService,
            IFileStorageService fileStorageService,
            ILogger<DeletePersonCommandHandler> logger)
        {
            _personRepository = personRepository;
            _unitOfWork = unitOfWork;
            _auditService = auditService;
            _fileStorageService = fileStorageService;
            _logger = logger;
        }

        public async Task<Result> Handle(DeletePersonCommand request, CancellationToken cancellationToken)
        {
            if (request.Id <= 0)
                return Result.Failure(DomainErrors.erPerson.InvalidId);

            Person? person = await _personRepository.GetByIdAsync(request.Id, cancellationToken);
            if (person is null)
                return Result.Failure(DomainErrors.erPerson.NotFound);

            var personSnapshot = new
            {
                person.Id,
                NationalNo = person.NationalNo.Number,
                FullName = person.FullName.GetFullName()
            };

            if (await _personRepository.HasLinkedRecordsAsync(request.Id, cancellationToken))
            {
                await _auditService.LogActionAsync(
                    action: "Delete",
                    entityName: "Person",
                    entityId: request.Id.ToString(),
                    oldValues: personSnapshot,
                    newValues: null,
                    isSuccess: false,
                    failureReason: DomainErrors.erPerson.CannotDeleteLinkedRecord.Name);

                return Result.Failure(DomainErrors.erPerson.CannotDeleteLinkedRecord);
            }

            string? imagePath = person.ImagePath;

            try
            {
                _personRepository.Delete(person);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to delete person {PersonId} from the database.", request.Id);
                return Result.Failure(DomainErrors.erPerson.DeleteFailed);
            }

            if (!string.IsNullOrWhiteSpace(imagePath))
            {
                try
                {
                    await _fileStorageService.DeleteAsync(imagePath.Trim(), CancellationToken.None);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(
                        ex,
                        "Failed to delete blob {BlobKey} after deleting person {PersonId}.",
                        imagePath,
                        request.Id);
                }
            }

            await _auditService.LogActionAsync(
                action: "Delete",
                entityName: "Person",
                entityId: request.Id.ToString(),
                oldValues: personSnapshot,
                newValues: null,
                isSuccess: true);

            return Result.Success();
        }
    }
}
