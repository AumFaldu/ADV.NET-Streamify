using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streamify.Models;
using FluentValidation;

namespace Streamify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayListController : ControllerBase
    {
        private readonly StreamifyContext _context;
        private readonly IValidator<PlayList> _validator;
        public PlayListController(StreamifyContext context, IValidator<PlayList> validator)
        {
            _context = context;
            _validator = validator;
        }
        [HttpGet]
        public async Task<ActionResult<List<PlayList>>> GetAll()
        {
            var data = await _context.PlayLists.ToListAsync();
            return Ok(data);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<PlayList>> GetById(int id)
        {
            var playList = await _context.PlayLists.FindAsync(id);
            return Ok(playList);
        }
        [HttpGet("User/{userId}")]
        public async Task<ActionResult<List<PlayList>>> GetByUserId(int userId)
        {
            try
            {
                var playLists = await _context.PlayLists
                    .Where(pl => pl.UserId == userId)
                    .ToListAsync();
                return Ok(playLists);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost]
        public async Task<ActionResult<PlayList>> Create([FromBody]PlayList playList)
        {
            try
            {
                var validationResult = await _validator.ValidateAsync(playList);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                await _context.PlayLists.AddAsync(playList);
                await _context.SaveChangesAsync();
                return Ok(playList);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<PlayList>> Update(int id,[FromBody] PlayList playList)
        {
            try
            {
                if (id != playList.PlayListId)
                {
                    return BadRequest();
                }
                var validationResult = await _validator.ValidateAsync(playList);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                _context.Entry(playList).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return Ok(playList);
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
                var playlist = await _context.PlayLists
                    .Include(p => p.PlayListWiseVideos)
                    .FirstOrDefaultAsync(p => p.PlayListId == id);

                if (playlist == null)
                    return NotFound();

                // Delete related playlist-video mappings
                if (playlist.PlayListWiseVideos?.Any() == true)
                    _context.PlayListWiseVideos.RemoveRange(playlist.PlayListWiseVideos);

                // Delete the playlist itself
                _context.PlayLists.Remove(playlist);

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
