using System.Data;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Streamify_Frontend.Models;

namespace Streamify_Frontend.Controllers
{
    public class CommentController : Controller
    {
        private readonly HttpClient _client;
        private readonly ILogger<CommentController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CommentController(IHttpClientFactory httpClientFactory, ILogger<CommentController> logger, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7073/api/Comments/Video");
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<ActionResult> Comment_List(int videoId)
        {
            var response = await _client.GetAsync($"Video/{videoId}");
            ViewBag.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual user ID
            ViewBag.VideoId = videoId;
            if (!response.IsSuccessStatusCode)
                return NotFound();
            var json = await response.Content.ReadAsStringAsync();
            var comments = JsonConvert.DeserializeObject<List<Comment>>(json);
            return View(comments);
        }
        public async Task<IActionResult> Comment_Add_Edit(int? videoId,int? id)
        {
            try
            {
                Comment comment = new Comment();
                if (id != null && id!=0)
                {
                    var response = await _client.GetAsync($"Video/{videoId}/{id}");
                    if (!response.IsSuccessStatusCode)
                    {
                        TempData["Error"] = "Comment not found.";
                        return RedirectToAction("Comment_List",new {videoId=videoId});
                    }
                    var json = await response.Content.ReadAsStringAsync();
                    comment = JsonConvert.DeserializeObject<Comment>(json);
                }
                else
                {
                    comment.VideoId = videoId ?? 0;
                }
                    return View(comment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while loading form for Comment ID {id}.");
                TempData["Error"] = "Unable to load form.";
                return RedirectToAction("Comment_List",new {videoId=videoId});
            }
        }
        [HttpPost]
        public async Task<IActionResult> Comment_Add_Edit(Comment comment)
        {
            if (!ModelState.IsValid)
            {
                return View(comment);
            }
            try
            {
                if (comment.CommentId == 0)
                {
                    comment.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual user ID
                    comment.Created = DateTime.Now;
                    comment.Modified = DateTime.Now;
                }
                else
                {
                    comment.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                    comment.Modified = DateTime.Now;
                }
                var content = new StringContent(JsonConvert.SerializeObject(comment), System.Text.Encoding.UTF8, "application/json");
                if (comment.CommentId == 0)
                {
                    comment.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual logged-in user ID
                    var response = await _client.PostAsync($"Video/{comment.VideoId}", content);
                    response.EnsureSuccessStatusCode();
                }
                else
                {
                    comment.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual logged-in user ID
                    var response = await _client.PutAsync($"Video/{comment.VideoId}/{comment.CommentId}", content);
                    response.EnsureSuccessStatusCode();
                }
                return RedirectToAction("Comment_List", new {videoId=comment.VideoId});
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding/editing comment.");
                TempData["Error"] = "Unable to save comment.";
                return View(comment);
            }
        }
        public async Task<ActionResult> Delete(int videoId,int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Video/{videoId}/{id}");
                if (!response.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Unable to delete comment.";
                    return RedirectToAction("Comment_List",new {videoId=videoId});
                }
                return RedirectToAction("Comment_List",new {videoId=videoId});
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting comment with ID {id}.");
                TempData["Error"] = "Unable to delete comment.";
                return RedirectToAction("Comment_List");
            }
        }
    }
}
