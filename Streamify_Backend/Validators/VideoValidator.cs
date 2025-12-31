using FluentValidation;
using Streamify.Models;
namespace Streamify.Validators
{
    public class VideoValidator:AbstractValidator<Video>
    {
        public VideoValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MinimumLength(3).WithMessage("Title must be at least 3 characters");
            RuleFor(x => x.VideoUrl)
                .NotEmpty().WithMessage("Video URL is required")
                .Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("Invalid video URL format");
            RuleFor(x=>x.ThumbnailUrl)
                .NotEmpty().WithMessage("Thumbnail URL is required")
                .Must(url => Uri.IsWellFormedUriString(url, UriKind.Absolute))
                .WithMessage("Invalid thumbnail URL format");
            
        }
    }
}
