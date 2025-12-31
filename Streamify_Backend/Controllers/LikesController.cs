using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streamify.Models;

namespace Streamify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LikesController : ControllerBase
    {
        private readonly StreamifyContext _context;
        public LikesController(StreamifyContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult<List<Like>>> GetAll()
        {
            var data = await _context.Likes.ToListAsync();
            return Ok(data);
        }
        [HttpPost("Video/{videoId}/User/{userId}")]
        public async Task<ActionResult<Like>> Create(int videoId,int userId)
        {
            try
            {
                var like = new Like
                {
                    VideoId = videoId,
                    UserId = userId
                };
                if (!(await _context.Likes.AnyAsync(v => v.VideoId == videoId && v.UserId == userId)))
                {
                    await _context.Likes.AddAsync(like);
                    await _context.SaveChangesAsync();
                }
                return Ok(like);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete("Video/{videoId}/User/{userId}")]
        public async Task<ActionResult<Like>> Delete(int videoId,int userId)
        {
            try
            {
                var like = await _context.Likes.FirstOrDefaultAsync(l=>l.VideoId==videoId && l.UserId==userId);
                _context.Likes.Remove(like);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("hasLiked/{videoId}/{userId}")]
        public async Task<ActionResult<bool>> HasUserLiked(int videoId, string userId)
        {
            if (!int.TryParse(userId, out int parsedUserId))
            {
                return BadRequest("Invalid userId");
            }

            bool hasLiked = await _context.Likes
                .AnyAsync(l => l.VideoId == videoId && l.UserId == parsedUserId);

            return Ok(hasLiked);
        }

        [HttpGet("Video/{videoId}")]
        public async Task<ActionResult<int>> GetLikes(int videoId)
        {
            var count = await _context.Likes.CountAsync(l => l.VideoId == videoId);
            return Ok(count);
        }

    }
}
