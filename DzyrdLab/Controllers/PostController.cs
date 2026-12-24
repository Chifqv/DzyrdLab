using DzyrdLab.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;

namespace DzyrdLab.Controllers
{
    public class PostController : Controller
    {
        private readonly PostRepository _posts;
        private readonly IWebHostEnvironment _env;

        private static readonly string[] AllowedExtensions =
            { ".pdf", ".png", ".jpg", ".jpeg", ".webp", ".doc", ".docx", ".ppt", ".pptx" };
        private static readonly string[] AllowedTypes =
            { "lesson", "worksheet", "presentation", "game" };
        private static readonly string[] AllowedGrades =
            { "preschool", "primary", "middle", "high" };
        private const long MaxFileSize = 10 * 1024 * 1024;

        private string UploadsPath => Path.Combine(_env.WebRootPath!, "uploads");

        public PostController(PostRepository posts, IWebHostEnvironment env)
        {
            _posts = posts;
            _env = env;
        }

        [HttpGet("/Post/Json")]
        public IActionResult List([FromQuery] bool mine = false)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            var posts = mine && !string.IsNullOrEmpty(email)
                ? _posts.GetPostsByAutor(email)
                : _posts.GetAll();
            return Json(posts);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(11 * 1024 * 1024)]
        public async Task<IActionResult> Create(
            IFormFile? ImageFile, string title, string description,
            string type, string grade, string topic)
        {
            var email = HttpContext.Session.GetString("UserEmail");
            if (string.IsNullOrEmpty(email))
                return RedirectToAction("Login", "Home");

            if (string.IsNullOrWhiteSpace(title) || title.Trim().Length > 120)
                return RedirectToAction("Profile", "Home");

            if (ImageFile == null || ImageFile.Length == 0 || ImageFile.Length > MaxFileSize)
                return RedirectToAction("Profile", "Home");

            var ext = Path.GetExtension(ImageFile.FileName).ToLowerInvariant();
            if (!AllowedExtensions.Contains(ext))
                return RedirectToAction("Profile", "Home");

            Directory.CreateDirectory(UploadsPath);
            var savedName = Guid.NewGuid().ToString("N") + ext;
            using (var stream = new FileStream(Path.Combine(UploadsPath, savedName), FileMode.Create))
            {
                await ImageFile.CopyToAsync(stream);
            }

            _posts.Create(
                title.Trim(),
                (description ?? "").Trim(),
                AllowedTypes.Contains(type) ? type : "lesson",
                AllowedGrades.Contains(grade) ? grade : "middle",
                string.IsNullOrWhiteSpace(topic) ? "Лексика" : topic.Trim(),
                email,
                HttpContext.Session.GetString("UserName") ?? "Автор DzyrdLab",
                savedName);

            return RedirectToAction("Profile", "Home");
        }

        [HttpGet("/Post/Download/{id}")]
        public IActionResult Download(string id, [FromQuery] bool download = false)
        {
            var post = _posts.TryGetById(id);
            if (post == null || string.IsNullOrEmpty(post.FileName)) return NotFound();

            var path = Path.Combine(UploadsPath, post.FileName);
            if (!System.IO.File.Exists(path)) return NotFound();

            var provider = new FileExtensionContentTypeProvider();
            provider.TryGetContentType(post.FileName, out var contentType);

            var safeTitle = string.Concat(post.Title.Split(Path.GetInvalidFileNameChars()));
            return PhysicalFile(path, contentType ?? "application/octet-stream",
                fileDownloadName: download ? safeTitle + Path.GetExtension(post.FileName) : null,
                enableRangeProcessing: true);
        }
    }
}