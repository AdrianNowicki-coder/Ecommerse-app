using System.ComponentModel.DataAnnotations;

namespace Ecommerse.App.Validations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter, AllowMultiple = false)]
    public class NoCensoredWordsAttribute : ValidationAttribute
    {
        private readonly string[] _censoredWords = { "kurwa", "cipa", "chuj" };

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null)
            {
                var productName = value.ToString().ToLower();

                if (_censoredWords.Any(cw => productName.Contains(cw.ToLower())))
                {
                    return new ValidationResult("Product name contains censored words.");
                }
            }

            return ValidationResult.Success;
        }
    }
}
