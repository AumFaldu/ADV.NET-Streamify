using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Streamify.Models;
using FluentValidation;

namespace Streamify.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly StreamifyContext _context;
        private readonly IValidator<Comment> _validator;
        public CommentsController(StreamifyContext context, IValidator<Comment> validator)
        {
            _context = context;
            _validator = validator;
        }
        [HttpGet]
        public async Task<ActionResult<List<Comment>>> GetAll()
        {
            try
            {
                return Ok(await _context.Comments.ToListAsync());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Comment>> GetById(int id)
        {
            try
            {
                var comment = await _context.Comments.FindAsync(id);
                return Ok(comment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("Video/{videoId}")]
        public async Task<ActionResult<List<Comment>>> GetByVideoId(int videoId)
        {
            try
            {
                var comments = await _context.Comments
     .Where(c => c.VideoId == videoId)
     .Include(c => c.User)
     .Select(c => new {
         c.CommentId,
         c.Content,
         c.UserId,
         c.VideoId,
         c.Created,
         c.Modified,
         UserName = c.User.UserName
     }).ToListAsync();

                return Ok(comments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpGet("Video/{videoId}/{id}")]
        public async Task<ActionResult<Comment>> GetByVideoIdAndCommentId(int videoId, int id)
        {
            try
            {
                var comment = await _context.Comments
                    .Where(c => c.VideoId == videoId && c.CommentId == id)
                    .Include(c => c.User)
                    .FirstOrDefaultAsync();
                return Ok(comment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPost("Video/{videoId}")]
        public async Task<IActionResult> Create([FromRoute]int videoId,[FromBody]Comment comment)
        {
            try
            {
                comment.Created = DateTime.Now;
                comment.Modified = DateTime.Now;
                comment.VideoId = videoId;
                var validationResult = await _validator.ValidateAsync(comment);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                _context.Comments.Add(comment);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = comment.CommentId }, comment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpPut("Video/{videoId}/{id}")]
        public async Task<IActionResult> Update(int videoId,int id,[FromBody] Comment comment)
        {
            try
            {
                if (id != comment.CommentId)
                    return BadRequest();
                comment.Modified = DateTime.Now;
                comment.VideoId = videoId;
                var validationResult = await _validator.ValidateAsync(comment);
                if (!validationResult.IsValid)
                {
                    return BadRequest(validationResult.Errors.Select(e => new
                    {
                        Property = e.PropertyName,
                        Error = e.ErrorMessage
                    }));
                }
                _context.Entry(comment).State = EntityState.Modified;
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
        [HttpDelete("Video/{videoId}/{id}")]
        public async Task<ActionResult<Comment>> Delete(int videoId,int id)
        {
            try
            {
                var comment = await _context.Comments.FindAsync(id);
                _context.Comments.Remove(comment);
                await _context.SaveChangesAsync();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
