using FluentValidation;
using Streamify.Models;
namespace Streamify.Validators
{
    public class PlayListValidator:AbstractValidator<PlayList>
    {
        public PlayListValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MinimumLength(3).WithMessage("Title must be at least 3 characters");
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MinimumLength(10).WithMessage("Description must be at least 10 characters");
        }
    }
}
