using System.ComponentModel.DataAnnotations;

namespace Astera.Tests.Unit.Helpers;

public static class ValidationHelper
{
    public static bool ValidateObject(object someObject)
    {
        return Validator.TryValidateObject(someObject, new ValidationContext(someObject), new List<ValidationResult>(), true);
    }
}
