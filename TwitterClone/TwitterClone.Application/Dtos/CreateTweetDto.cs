using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TwitterClone.Application.Validators;

namespace TwitterClone.Application.Dtos
{
    public class CreateTweetDto : IValidatableObject
    {
        [Required]
        public required string Content { get; set; }
        
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            return TweetContentValidator.Validate(Content, nameof(Content));
        }
    }
}
