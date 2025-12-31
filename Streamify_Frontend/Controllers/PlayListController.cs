using System.Text;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Streamify_Frontend.Models;

namespace Streamify_Frontend.Controllers
{
    public class PlayListController : Controller
    {
        private readonly HttpClient _client;
        private readonly ILogger<PlayListController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public PlayListController(IHttpClientFactory httpClientFactory, ILogger<PlayListController> logger,IHttpContextAccessor httpContextAccessor) 
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7073/api/PlayList");
            _logger = logger;
            _httpContextAccessor= httpContextAccessor;

        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> MyPlayList()
        {
            try
            {
                int userId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual logged-in user ID
                //int userId = 2; // Replace this with actual logged-in user ID
                var response = await _client.GetAsync($"PlayList/User/{userId}");
                if (!response.IsSuccessStatusCode)
                    return NotFound();

                var json = await response.Content.ReadAsStringAsync();
                var playLists = JsonConvert.DeserializeObject<List<PlayList>>(json);
                return View(playLists);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching playlists.");
                TempData["Error"] = "Unable to load playlists.";
                return RedirectToAction("Index","Video");
            }
        }
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var response = await _client.DeleteAsync($"PlayList/{id}");
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting playlist with ID {id}.");
                TempData["Error"] = "Unable to delete playlist.";
            }
            return RedirectToAction("MyPlayList");
        }
        public async Task<IActionResult> AddEdit(int? id)
        {
            try
            {
                PlayList playList = new PlayList();

                playList.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual logged-in user ID
                if (id != null)
                {
                    var response = await _client.GetAsync($"PlayList/{id}");
                    if (!response.IsSuccessStatusCode)
                    {
                        TempData["Error"] = "PlayList not found.";
                        return RedirectToAction("MyPlayList");
                    }
                    var json = await response.Content.ReadAsStringAsync();
                    playList = JsonConvert.DeserializeObject<PlayList>(json);
                }
                return View("PlayList_Add_Edit", playList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while loading form for PlayList ID {id}.");
                TempData["Error"] = "Unable to load form.";
                return RedirectToAction("MyPlayList");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddEdit(PlayList playList)
        {
            if (!ModelState.IsValid)
                return View("PlayList_Add_Edit", playList);
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(playList), Encoding.UTF8, "application/json");
                if (playList.PlayListId == 0)
                {
                    playList.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual logged-in user ID
                    var response = await _client.PostAsync("PlayList", content);
                    response.EnsureSuccessStatusCode();
                }
                else
                {
                    playList.UserId = _httpContextAccessor.HttpContext.Session.GetInt32("UserId").Value; // Replace with actual logged-in user ID
                    var response = await _client.PutAsync($"PlayList/{playList.PlayListId}", content);
                    response.EnsureSuccessStatusCode();
                }
                return RedirectToAction("MyPlayList");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while saving playlist with ID {playList.PlayListId}.");
                TempData["Error"] = "Unable to save playlist.";
                return View("PlayList_Add_Edit", playList);
            }
        }
    }
}
