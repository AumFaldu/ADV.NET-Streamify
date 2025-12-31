using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streamify.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using FluentValidation;
namespace Streamify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly StreamifyContext _context;
        private readonly IConfiguration _configuration;
        private readonly IValidator<User> _validator;
        public UserController(StreamifyContext context, IConfiguration configuration, IValidator<User> validator)
        {
            _context = context;
            _configuration = configuration;
            _validator = validator;
        }
        // 🔑 Generate Token with Role & Expiry from appsettings.json
        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.Role)
            };

            var expiryMinutes = Convert.ToDouble(jwtSettings["TokenExpiryMinutes"]);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddMinutes(expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ✅ LOGIN API
        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] User loginUser)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.UserName == loginUser.UserName && u.Password == loginUser.Password && u.Email == loginUser.Email && u.Role == loginUser.Role);

            if (user == null)
                return Unauthorized(new { message = "Invalid username or password or email" });

            var token = GenerateJwtToken(user);

            return Ok(new
            {
                token,
                user = new { user.UserId, user.UserName, user.Password,user.Email, user.Role }
            });
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<ActionResult<List<User>>> GetAll()
        {
            try
            {
                return Ok(await _context.Users.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("paged")]
        public async Task<ActionResult<object>> GetPagedUsers(int pageNumber=1, int pageSize = 10)
        {
            try
            {
                if (pageNumber <= 0) pageNumber = 1;
                if (pageSize <= 0) pageSize = 10;

                var totalRecords = await _context.Users.CountAsync();

                var users = await _context.Users
                    .OrderBy(u => u.UserId) // adjust as per your primary key
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                return Ok(new
                {
                    totalRecords = totalRecords,
                    pageNumber,
                    pageSize,
                    data = users
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetById(int id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody]User user)
        {
            try
            {
                user.Created = DateTime.Now;
                user.Modified = DateTime.Now;
                var validationResult = await _validator.ValidateAsync(user);
                if(!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = user.UserId }, user);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,[FromBody]User user)
        {
            try
            {
                if (id != user.UserId)
                    return BadRequest();
                user.Modified = DateTime.Now;
                var validationResult = await _validator.ValidateAsync(user);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                _context.Entry(user).State = EntityState.Modified;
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
                var user = await _context.Users
                    .Include(u => u.Videos)
                        .ThenInclude(v => v.Comments)
                    .Include(u => u.Videos)
                        .ThenInclude(v => v.Likes)
                    .Include(u => u.Videos)
                        .ThenInclude(v => v.PlayListWiseVideos)
                    .Include(u => u.PlayLists)
                        .ThenInclude(p => p.PlayListWiseVideos)
                    .FirstOrDefaultAsync(u => u.UserId == id);

                if (user == null)
                    return NotFound();

                // Delete all videos and their dependencies
                foreach (var video in user.Videos.ToList())
                {
                    if (video.Comments?.Any() == true)
                        _context.Comments.RemoveRange(video.Comments);

                    if (video.Likes?.Any() == true)
                        _context.Likes.RemoveRange(video.Likes);

                    if (video.PlayListWiseVideos?.Any() == true)
                        _context.PlayListWiseVideos.RemoveRange(video.PlayListWiseVideos);

                    _context.Videos.Remove(video);
                }

                // Delete all playlists and their mappings
                foreach (var playlist in user.PlayLists.ToList())
                {
                    if (playlist.PlayListWiseVideos?.Any() == true)
                        _context.PlayListWiseVideos.RemoveRange(playlist.PlayListWiseVideos);

                    _context.PlayLists.Remove(playlist);
                }

                // Finally, delete the user
                _context.Users.Remove(user);

                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.InnerException?.Message ?? ex.Message);
            }
        }

    }
}
