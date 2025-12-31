using System.Net.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Streamify_Frontend.Models;

namespace Streamify_Frontend.Controllers
{
    public class PlayListWiseVideoController : Controller
    {
        private readonly HttpClient _client;
        private readonly ILogger<PlayListWiseVideoController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public PlayListWiseVideoController(IHttpClientFactory httpClientFactory, ILogger<PlayListWiseVideoController> logger, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7073/api/PlayListWiseVideos");
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<IActionResult> MyPlayListWiseVideos(int id,int userId)
        {
            try
            {
                userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                //userId = 2; // Replace this with actual logged-in user ID
                var response = await _client.GetAsync($"PlayListWiseVideos/PlayList/{id}/User/{userId}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                var playListWiseVideos = JsonConvert.DeserializeObject<List<PlayListWiseVideo>>(json);
                return View(playListWiseVideos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching playlist-wise videos.");
                TempData["Error"] = "Unable to load playlist videos.";
                return RedirectToAction("Index", "Video");
            }
            }
        public async Task<IActionResult> Add()
        {
            try
            {
                PlayListWiseVideo playListWiseVideo = new PlayListWiseVideo();
                return View("MyPlayListWiseVideos", playListWiseVideo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching playlist videos for adding.");
                TempData["Error"] = "Unable to load playlist videos for adding.";
                return RedirectToAction("Watch");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Add(PlayListWiseVideo playListWiseVideo)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    playListWiseVideo.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                    var content = new StringContent(JsonConvert.SerializeObject(playListWiseVideo), System.Text.Encoding.UTF8, "application/json");
                    var response = await _client.PostAsync("PlayListWiseVideos", content);
                    if (response.IsSuccessStatusCode)
                    {
                        return RedirectToAction("MyPlayListWiseVideos", new { id = playListWiseVideo.PlayListId, userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value });
                    }
                    var errorMessage = await response.Content.ReadAsStringAsync();
                    TempData["Error"] = errorMessage;
                    return RedirectToAction("Watch", "Video", new { id = playListWiseVideo.VideoId });
                }
                TempData["Error"] = "Invalid data submitted.";
                return RedirectToAction("Watch", "Video", new { id = playListWiseVideo.VideoId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding playlist video.");
                TempData["Error"] = "Unable to add playlist video.";
                return RedirectToAction("Watch", "Video", new { id = playListWiseVideo.VideoId });
            }
        }
        public async Task<IActionResult> Delete(int id,int videoId)
        {
            int userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
            try
            {
                var response = await _client.DeleteAsync($"PlayListWiseVideos/PlayList/{id}/Video/{videoId}");
                response.EnsureSuccessStatusCode();
                return RedirectToAction("MyPlayListWiseVideos", new { id = id, userId = userId });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting playlist video with ID {id}.");
                TempData["Error"] = "Unable to delete playlist video.";
                return RedirectToAction("MyPlayListWiseVideos", new { id = id, userId = userId });
            }
        }
    }
}
