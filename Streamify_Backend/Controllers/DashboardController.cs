using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Streamify.Models;
using Microsoft.EntityFrameworkCore;

namespace Streamify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly StreamifyContext _context;

        public DashboardController(StreamifyContext context)
        {
            _context = context;
        }

        [HttpGet("GetDashboardData/{userId}")]
        public async Task<IActionResult> GetDashboardData(int userId)
        {
            var users = await _context.Users.ToListAsync();
            var videos = await _context.Videos.ToListAsync();
            var likes = await _context.Likes.ToListAsync();
            var comments = await _context.Comments.ToListAsync();
            var data = new
            {
                totalUsers = users.Count,
                totalLikes = likes.Count,
                totalComments = comments.Count,
                totalVideos = videos.Count,
                userLikes = likes.Where(u=>u.UserId==userId).Count(),
                userComments = comments.Where(u => u.UserId == userId).Count(),
                userVideos = videos.Where(u => u.UserId == userId).Count(),
            };

            return Ok(data);
        }
    }
}
