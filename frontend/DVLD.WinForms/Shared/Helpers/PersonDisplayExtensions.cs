using DVLD.Contracts.Persons;
using System.Collections.Generic;
using System.Linq;

namespace DVLD.WinForms.Shared.Helpers;

public static class PersonDisplayExtensions
{
    public static string GetFullName(this PersonResponse person)
    {
        var parts = new[] { person.FirstName, person.SecondName, person.ThirdName, person.LastName };
        return string.Join(" ", parts.Where(part => !string.IsNullOrWhiteSpace(part)).Select(p => p!.Trim()));
    }

    public static string GetFullAddress(this PersonResponse person)
    {
        var region = string.Join(" ", new[] { person.State, person.ZipCode }
            .Where(part => !string.IsNullOrWhiteSpace(part))
            .Select(p => p!.Trim()));

        var parts = new List<string>(4);
        if (!string.IsNullOrWhiteSpace(person.Street)) parts.Add(person.Street.Trim());
        if (!string.IsNullOrWhiteSpace(person.City)) parts.Add(person.City.Trim());
        if (!string.IsNullOrWhiteSpace(region)) parts.Add(region);
        if (!string.IsNullOrWhiteSpace(person.CountryName)) parts.Add(person.CountryName.Trim());

        return parts.Count > 0 ? string.Join(", ", parts) : "—";
    }
}
