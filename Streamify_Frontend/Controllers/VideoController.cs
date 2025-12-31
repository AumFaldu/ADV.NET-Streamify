using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Streamify_Frontend.Models;

namespace Streamify_Frontend.Controllers
{
    public class VideoController : Controller
    {
        private readonly HttpClient _client;
        private readonly ILogger<VideoController> _logger;  
        private readonly HttpClient _likeClient;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public VideoController(IHttpClientFactory httpClientFactory, ILogger<VideoController> logger, IHttpContextAccessor httpContextAccessor)
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7073/api/Video");
            _logger = logger;
            _likeClient = httpClientFactory.CreateClient();
            _likeClient.BaseAddress = new Uri("https://localhost:7073/api/Likes");
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<ActionResult> Index()
        {
            var response = await _client.GetAsync("Video");
            var json = await response.Content.ReadAsStringAsync();
            var list = JsonConvert.DeserializeObject<List<Video>>(json);
            var role = _httpContextAccessor.HttpContext.Session.GetString("UserRole");
            ViewBag.Role = role;
            return View(list);
        }
        public async Task<ActionResult> Watch(int id)
        {
            var videoResponse = await _client.GetAsync($"Video/{id}");
            if (!videoResponse.IsSuccessStatusCode)
                return NotFound();
            var videoJson = await videoResponse.Content.ReadAsStringAsync();
            var video = JsonConvert.DeserializeObject<Video>(videoJson);
            int userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
            //int userId = Convert.ToInt32(userID); // Replace this with actual logged-in user ID
            ViewBag.UserId = userId;
            var likeCountResponse = await _likeClient.GetAsync($"Likes/Video/{id}");
            var likeCountJson = await likeCountResponse.Content.ReadAsStringAsync();
            int likeCount = JsonConvert.DeserializeObject<int>(likeCountJson);
            ViewBag.LikeCount = likeCount;
            var hasLikedResponse = await _likeClient.GetAsync($"Likes/hasLiked/{id}/{userId}");
            var hasLikedJson = await hasLikedResponse.Content.ReadAsStringAsync();
            ViewBag.HasUserLiked = bool.TryParse(hasLikedJson, out var result) && result;
            var playlistsResponse = await _client.GetAsync($"https://localhost:7073/api/PlayList/User/{userId}");
            var role = _httpContextAccessor.HttpContext.Session.GetString("UserRole");
            ViewBag.Role = role;
            if (playlistsResponse.IsSuccessStatusCode)
            {
                var playlistsJson = await playlistsResponse.Content.ReadAsStringAsync();
                var playlists = JsonConvert.DeserializeObject<List<PlayList>>(playlistsJson);
                ViewBag.PlayLists = playlists;
            }
            else
            {
                ViewBag.PlayLists = new List<PlayList>();
            }
            return View(video);
        }

        public async Task<IActionResult> MyVideos(bool? isShort)
        {
            int userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
            //int userId = 2; // Replace this with actual logged-in user ID
            var response = await _client.GetAsync($"Video/Users/{userId}");
            if (!response.IsSuccessStatusCode)
                return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var videos = JsonConvert.DeserializeObject<List<Video>>(json);
            if (!isShort.HasValue)
            {
                isShort = false;
            }
            var filteredVideos = videos?.Where(v => v.IsShort == isShort.Value).ToList();

            ViewBag.IsShort = isShort;
            return View(filteredVideos);
        }
        public async Task<IActionResult> Video_Add_Edit(int? id)
        {
            try
            {
                Video video = new Video();
                if (id !=null)
                {
                    var response = await _client.GetAsync($"Video/{id}");
                    if(!response.IsSuccessStatusCode)
                    {
                        TempData["Error"] = "Video not found.";
                        return RedirectToAction("MyVideos");
                    }
                    var json = await response.Content.ReadAsStringAsync();
                    video = JsonConvert.DeserializeObject<Video>(json);
                }
                return View(video);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while loading form for Video ID {id}.");
                TempData["Error"] = "Unable to load form.";
                return RedirectToAction("MyVideos");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Video_Add_Edit(Video video)
        {
            if (!ModelState.IsValid)
            {
                return View(video);
            }
            try
            {
                if (video.VideoId == 0)
                {
                    video.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                    //video.UserId = 2; // Replace with actual user ID
                    video.Created = DateTime.Now;
                    video.Modified = DateTime.Now;
                }
                else
                {
                    video.Modified = DateTime.Now;
                }
                var content = new StringContent(JsonConvert.SerializeObject(video), System.Text.Encoding.UTF8, "application/json");
                if (video.VideoId == 0)
                {
                    video.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                    //video.UserId = 2; // Replace with actual logged-in user ID
                    var response = await _client.PostAsync("Video", content);
                    response.EnsureSuccessStatusCode();
                }
                else
                {
                    var response = await _client.PutAsync($"Video/{video.VideoId}", content);
                    response.EnsureSuccessStatusCode();
                }
                return RedirectToAction("MyVideos");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while adding/editing video.");
                TempData["Error"] = "Unable to save video.";
                return View(video);
            }
        }
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"Video/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting user with ID {id}.");
                TempData["Error"] = "Unable to delete video.";
            }
            var referer = Request.Headers["Referer"].ToString();

            if (!string.IsNullOrEmpty(referer) && referer.Contains("MyVideos", StringComparison.OrdinalIgnoreCase))
            {
                return RedirectToAction("MyVideos", "Video");
            }
            else
            {
                return RedirectToAction("Index", "Video");
            }
        }
        [HttpPost]
        public async Task<IActionResult> Like_Add([FromQuery]int videoId)
        {
            try
            {
                int userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                //int userId = 2;
                var response = await _likeClient.PostAsync($"Likes/Video/{videoId}/User/{userId}", null);
                response.EnsureSuccessStatusCode();
                var likeCountResponse = await _likeClient.GetAsync($"Likes/Video/{videoId}");
                var likeCountJson = await likeCountResponse.Content.ReadAsStringAsync();
                int likeCount = JsonConvert.DeserializeObject<int>(likeCountJson);
                return Json(new { count = likeCount });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error liking video ID {videoId}");
                return StatusCode(500);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Like_Remove([FromQuery]int videoId)
        {
            try
            {
                int userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                //int userId = 2;
                var response = await _likeClient.DeleteAsync($"Likes/Video/{videoId}/User/{userId}");
                response.EnsureSuccessStatusCode();

                // Get updated count
                var likeCountResponse = await _likeClient.GetAsync($"Likes/Video/{videoId}");
                var likeCountJson = await likeCountResponse.Content.ReadAsStringAsync();
                int likeCount = JsonConvert.DeserializeObject<int>(likeCountJson);
                return Json(new { count = likeCount });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error unliking video ID {videoId}");
                return StatusCode(500);
            }
        }
        public async Task<IActionResult> LikedVideos()
        {
            try
            {
                int userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value;
                //int userId = 2; // Replace with actual logged-in user ID
                var response = await _client.GetAsync($"Video/LikedVideos/User/{userId}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();
                var json = await response.Content.ReadAsStringAsync();
                var likedVideos = JsonConvert.DeserializeObject<List<Video>>(json);
                return View(likedVideos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching liked videos.");
                TempData["Error"] = "Unable to fetch liked videos.";
                return RedirectToAction("Index");
            }
        }
    }
}
