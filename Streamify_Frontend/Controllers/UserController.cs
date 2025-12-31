using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using Streamify_Frontend.Models;
using System.Text;
namespace Streamify_Frontend.Controllers
{
    public class UserController : Controller
    {
        private readonly HttpClient _client;
        private readonly ILogger<UserController> _logger;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly AuthService _authService;
        // ✅ Constructor injection for HttpClient and IHttpContextAccessor
        public UserController(IHttpClientFactory httpClientFactory,ILogger<UserController> logger,IHttpContextAccessor httpContextAccessor,AuthService authService) 
        {
            _client = httpClientFactory.CreateClient();
            _client.BaseAddress = new Uri("https://localhost:7073/api/User");
            _logger = logger;
            _httpContextAccessor = httpContextAccessor;
            _authService = authService;

        }
        // ✅ Adds JWT token from session to request headers
        private void AddJwtToken()
        {
            var token = _httpContextAccessor.HttpContext.Session.GetString("JWTToken");
            if (!string.IsNullOrEmpty(token))
            {
                _client.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
            }
        }
        public IActionResult Login()
        {
            // ✅ Clear any previous session data
            _httpContextAccessor.HttpContext.Session.Clear();
            ViewBag.Error = null; // ❌ Reset error message
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Login(User user)
        {
            // ✅ Call AuthService for authentication
            var jsonData = await _authService.AuthenticateUserAsync(user.UserName, user.Password, user.Email, user.Role);

            // ❌ If authentication fails
            if (jsonData == null)
            {
                ViewBag.Error = "Invalid credentials.";
                return View();
            }

            // ✅ Deserialize JSON response
            var data = JsonConvert.DeserializeObject<Dictionary<string, dynamic>>(jsonData);
            string token = data["token"];

            // ❌ If token is empty, login failed
            if (string.IsNullOrEmpty(token))
            {
                ViewBag.Error = "Invalid credentials.";
                return View();
            }

            // ✅ Store token & role in session
            _httpContextAccessor.HttpContext.Session.SetString("JWTToken", token);
            _httpContextAccessor.HttpContext.Session.SetString("UserRole", user.Role);
            int userId = data["user"]["userId"];
            _httpContextAccessor.HttpContext.Session.SetInt32("UserId", userId);

            // ✅ Redirect to home/index
            return RedirectToAction("Index", "Home");
        }
        public IActionResult Registration(int UserID)
        {
            User user = new User();
            if (UserID == 0) 
            {
                ViewData["Title"] = "Add User";
            }
            else
            {
                ViewData["Title"] = "Edit User";
            }
            user.UserId = UserID;
                return View(user);
        }
        // ✅ Displays list of users (only if token is valid)
        public async Task<IActionResult> Index(int pageNumber=1,int pageSize=10)
        {
            try
            {
                AddJwtToken(); // 🔑 Add token before calling API
                var response = await _client.GetAsync($"User/paged?pageNumber={pageNumber}&pageSize={pageSize}");
                //var response = await _client.GetAsync("User");
                // 🔒 Redirect to login if unauthorized
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return RedirectToAction("Login", "User");
                }
                // ✅ Deserialize response into user list
                response.EnsureSuccessStatusCode();
                var json = await response.Content.ReadAsStringAsync();
                //var list = JsonConvert.DeserializeObject<List<User>>(json);
                dynamic result = JsonConvert.DeserializeObject<dynamic>(json);
                var users = JsonConvert.DeserializeObject<List<User>>(result.data.ToString());

                // Pass paging info to View
                ViewBag.TotalRecords = (int)result.totalRecords;
                ViewBag.PageNumber = (int)result.pageNumber;
                ViewBag.PageSize = (int)result.pageSize;
                return View(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching users.");
                TempData["Error"] = "Unable to load users.";
                return View(new List<User>());
            }
        }
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                AddJwtToken(); // 🔑 Ensure token is added for DELETE request
                var response = await _client.DeleteAsync($"User/{id}");
                if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    return RedirectToAction("Login", "User");
                }
                response.EnsureSuccessStatusCode();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while deleting user with ID {id}.");
                TempData["Error"] = "Unable to delete user.";
            }
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> AddEdit(int? id)
        {
            try
            {
                User user = new User();
                if (id != null)
                {
                    AddJwtToken(); // 🔑 Ensure token is added for GET request
                    var response = await _client.GetAsync($"User/{id}");
                    if (!response.IsSuccessStatusCode)
                    {
                        TempData["Error"] = "User not found.";
                        return RedirectToAction("Index");
                    }
                    var json = await response.Content.ReadAsStringAsync();
                    user = JsonConvert.DeserializeObject<User>(json);
                }
                return View("Registration",user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while loading form for User ID {id}.");
                TempData["Error"] = "Unable to load form.";
                return RedirectToAction("Index");
            }
        }
        [HttpPost]
        public async Task<IActionResult> AddEdit(User user)
        {
            if (!ModelState.IsValid)
                return View("Registration",user);
            try
            {
                var content = new StringContent(JsonConvert.SerializeObject(user), Encoding.UTF8, "application/json");
                if (user.UserId == 0)
                {
                    AddJwtToken(); // 🔑 Ensure token is added for POST request
                    var response = await _client.PostAsync("User", content);
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return RedirectToAction("Login", "User");
                    }
                    response.EnsureSuccessStatusCode();
                }
                else
                {
                    AddJwtToken(); // 🔑 Ensure token is added for PUT request
                    var response = await _client.PutAsync($"User/{user.UserId}", content);
                    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    {
                        return RedirectToAction("Login", "User");
                    }
                    response.EnsureSuccessStatusCode();
                }
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred while saving user with ID {user.UserId}.");
                TempData["Error"] = "Unable to save user.";
                return View("Registration",user);
            }
        }
        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await Task.CompletedTask;
            return RedirectToAction("Login");
        }

    }
}
