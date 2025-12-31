using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streamify.Models;
using FluentValidation;
namespace Streamify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VideoController : ControllerBase
    {
        private readonly StreamifyContext _context;
        private readonly IValidator<Video> _validator;
        public VideoController(StreamifyContext context, IValidator<Video> validator)
        {
            _context = context;
            _validator = validator;
        }
        [HttpGet]
        public async Task<ActionResult<List<Video>>> GetAll()
        {
            try
            {
                return Ok(await _context.Videos.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Video>> GetById(int id)
        {
            try
            {
                var video = await _context.Videos.FindAsync(id);
                return Ok(video);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]Video video)
        {
            try
            {
                video.Created = DateTime.Now;
                video.Modified = DateTime.Now;
                var validationResult = await _validator.ValidateAsync(video);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                _context.Videos.Add(video);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = video.VideoId }, video);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,[FromBody] Video video)
        {
            try
            {
                if (id != video.VideoId)
                    return BadRequest();
                video.Modified = DateTime.Now;
                var validationResult = await _validator.ValidateAsync(video);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                _context.Entry(video).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var video = await _context.Videos
                    .Include(v => v.Comments)
                    .Include(v => v.PlayListWiseVideos)
                    .Include(v => v.Likes)
                    .FirstOrDefaultAsync(v => v.VideoId == id);

                if (video == null)
                    return NotFound();

                // Delete related comments
                if (video.Comments?.Any() == true)
                    _context.Comments.RemoveRange(video.Comments);

                // Delete related playlist mappings
                if (video.PlayListWiseVideos?.Any() == true)
                    _context.PlayListWiseVideos.RemoveRange(video.PlayListWiseVideos);

                // Delete related likes
                if (video.Likes?.Any() == true)
                    _context.Likes.RemoveRange(video.Likes);

                // Delete the video itself
                _context.Videos.Remove(video);

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }
        }
        [HttpGet("Users/{id}")]
        public async Task<ActionResult<List<Video>>> GetVideosByUserId(int id)
        {
            var videos = await _context.Videos.Where(v => v.UserId == id).ToListAsync();
            return Ok(videos);
        }
        [HttpGet("LikedVideos/User/{UserId}")]
        public async Task<ActionResult<List<Video>>> GetLikedVideosByUserId(int UserId)
        {
            try
            {
                var likedVideos = await _context.Likes
                    .Where(l => l.UserId == UserId)
                    .Select(l => l.Video)
                    .ToListAsync();
                return Ok(likedVideos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("Search")]
        public async Task<ActionResult<List<Video>>> SearchVideos([FromQuery] string? title, [FromQuery] bool? isShort,[FromQuery] int id)
        {
            try
            {
                var query = _context.Videos.AsQueryable();
                if (id > 0)
                    query = query.Where(v => v.VideoId == id);
                if (!string.IsNullOrEmpty(title))
                    query = query.Where(v => v.Title != null && v.Title.Contains(title));
                if (isShort.HasValue)
                    query = query.Where(v => v.IsShort == isShort.Value);
                return Ok(await query.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
