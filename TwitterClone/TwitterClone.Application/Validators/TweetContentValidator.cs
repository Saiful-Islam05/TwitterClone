using System.ComponentModel.DataAnnotations;

namespace TwitterClone.Application.Validators
{
    public static class TweetContentValidator
    {
        public const int MaxLength = 280;

        public static IEnumerable<ValidationResult> Validate(string content, string memberName)
        {
            if (string.IsNullOrWhiteSpace(content))
            {
                yield return new ValidationResult(
                    "Tweet content cannot be empty.", new[] { memberName });
            }
            else if (content.Length > MaxLength)
            {
                yield return new ValidationResult(
                    $"Tweet cannot exceed {MaxLength} characters.", new[] { memberName });
            }
        }
    }
}