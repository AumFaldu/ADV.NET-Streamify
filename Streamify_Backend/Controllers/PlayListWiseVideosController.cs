using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streamify.Models;
using FluentValidation;

namespace Streamify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayListWiseVideosController : ControllerBase
    {
        private readonly StreamifyContext _context;
        private readonly IValidator<PlayListWiseVideo> _validator;
        public PlayListWiseVideosController(StreamifyContext context, IValidator<PlayListWiseVideo> validator)
        {
            _context = context;
            _validator = validator;
        }
        [HttpGet]
        public async Task<ActionResult<List<PlayListWiseVideo>>> GetAll()
        {
            var data = await _context.PlayListWiseVideos.ToListAsync();
            return Ok(data);
        }
        [HttpGet("PlayList/{id}/User/{userId}")]
        public async Task<ActionResult<List<PlayListWiseVideo>>> GetById(int id,int userId)
        {
            try
            {
                var data = await _context.PlayListWiseVideos
                .Include(p => p.Video)
                .Include(p => p.PlayList)
                .Where(p => p.UserId == userId && p.PlayListId == id)
                .ToListAsync();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost]
        public async Task<ActionResult<PlayListWiseVideo>> Create(PlayListWiseVideo playListWiseVideo)
        {
            try
            {
                var exists = await _context.PlayListWiseVideos
                    .AnyAsync(p => p.PlayListId == playListWiseVideo.PlayListId && p.VideoId == playListWiseVideo.VideoId && p.UserId==playListWiseVideo.UserId);
                if(exists)
                {
                    return BadRequest("This video is already added to the playlist.");
                }
                var validationResult = await _validator.ValidateAsync(playListWiseVideo);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                await _context.PlayListWiseVideos.AddAsync(playListWiseVideo);
                await _context.SaveChangesAsync();
                return Ok(playListWiseVideo);

            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete("PlayList/{id}/Video/{videoId}")]
        public async Task<ActionResult<PlayListWiseVideo>> Delete(int id,int videoId)
        {
            try
            {
                var playListWiseVideo = await _context.PlayListWiseVideos
            .FirstOrDefaultAsync(p => p.PlayListId == id && p.VideoId == videoId); 
                _context.PlayListWiseVideos.Remove(playListWiseVideo);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
