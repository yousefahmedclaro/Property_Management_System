using Identity.Domain.JasonObjects;
using static Claro.Application.Common.Constants;

namespace Identity.Application.Commons.Models
{
    public class FullNameDto
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public FullName ToFullName()
        {
            var firstName = FirstName?.Length >= NameMaxLength
                ? FirstName[..NameMaxLength]
                : FirstName;

            var lastName = LastName?.Length >= NameMaxLength
                ? LastName[..NameMaxLength]
                : LastName;

            return (FullName) (firstName, lastName);
        }

        public static FullNameDto Create(string firstName, string lastName) => new()
        {
            FirstName = firstName,
            LastName = lastName
        };

        public static FullNameDto Create(FullName source) => new()
        {
            FirstName = source.FirstName,
            LastName = source.LastName
        };
    }
}
