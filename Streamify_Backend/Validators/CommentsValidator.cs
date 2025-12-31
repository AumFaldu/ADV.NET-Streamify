using FluentValidation;
using Streamify.Models;
namespace Streamify.Validators
{
    public class CommentsValidator:AbstractValidator<Comment>
    {
        public CommentsValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required")
                .MinimumLength(1).WithMessage("Content must be at least 1 character");
            
        }
    }
}
