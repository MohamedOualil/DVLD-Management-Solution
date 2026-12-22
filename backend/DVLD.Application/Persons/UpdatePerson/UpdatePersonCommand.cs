using DVLD.Application.Abstractions.Messaging;
using DVLD.Application.Abstractions.Storage;

namespace DVLD.Application.Persons.UpdatePerson
{
    public sealed class UpdatePersonCommand : ICommand
    {
        public int Id { get; init; }
        public required string FirstName { get; init; }
        public string? SecondName { get; init; }
        public string? ThirdName { get; init; }
        public required string LastName { get; init; }
        public DateTime DateOfBirth { get; init; }
        public short Gender { get; init; }
        public required string Street { get; init; }
        public required string City { get; init; }
        public required string State { get; init; }
        public required string ZipCode { get; init; }
        public int NationalityCountry { get; init; }
        public required string Phone { get; init; }
        public string? Email { get; init; }
        public PhotoUploadData? Photo { get; init; }
        public bool RemovePhoto { get; init; }
    }
}
