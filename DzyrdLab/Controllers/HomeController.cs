using DzyrdLab.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text.Json;

namespace DzyrdLab.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly string _filePath = "users.json";

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult Catalog()
        {
            return View();
        }
        public IActionResult Login()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }


        private List<UserAccount> LoadUsers()
        {
            if (!System.IO.File.Exists(_filePath)) return new List<UserAccount>();
            var json = System.IO.File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<UserAccount>>(json) ?? new List<UserAccount>();
        }

        private void SaveUsers(List<UserAccount> users)
        {
            var json = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
            System.IO.File.WriteAllText(_filePath, json);
        }

        [HttpPost]
        public IActionResult Register(string name, string email, string password, string role)
        {
            var users = LoadUsers();

            if (users.Any(u => u.Email == email))
            {
                ViewBag.RegisterError = "Эта почта уже занята";
                ViewBag.ActiveTab = "register";
                return View("Login");
            }

            users.Add(new UserAccount { Name = name, Email = email, Password = password, Role = role });
            SaveUsers(users);

            HttpContext.Session.SetString("UserEmail", email);
            HttpContext.Session.SetString("UserName", name);

            return RedirectToAction("Profile");
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user == null)
            {
                ViewBag.LoginError = "Неверная почта или пароль";
                return View();
            }

            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserName", user.Name);

            return RedirectToAction("Profile");
        }

        public IActionResult Profile()
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var user = LoadUsers().FirstOrDefault(u => u.Email == email);

            user ??= new UserAccount { Name = "Агунда Дзагоева", Email = "test@mail.ru", About = "Школа № 7" };

            return View(user);
        }

        [HttpPost]
        public IActionResult UpdateProfile(string name, string email, string role, string about)
        {
            var currentEmail = HttpContext.Session.GetString("UserEmail");
            var users = LoadUsers();
            var user = users.FirstOrDefault(u => u.Email == currentEmail);

            if (user != null)
            {
                user.Name = name;
                user.Email = email;
                user.Role = role;
                user.About = about ?? "";
                SaveUsers(users);

                HttpContext.Session.SetString("UserEmail", email);
                HttpContext.Session.SetString("UserName", name);
            }

            return RedirectToAction("Profile");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); 
            return RedirectToAction("Index");
        }

       
    }
}

