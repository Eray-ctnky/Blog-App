using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using AdminBlog.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdminBlog.Controllers
{
    public class BlogController : Controller
    {
        private readonly ILogger<BlogController> _logger;
        private readonly BlogContext _context;

        public BlogController(ILogger<BlogController> logger, BlogContext context)
        {
            _logger = logger;
            _context = context;
        }
 public IActionResult Index()
        {   
            var list = _context.Blogs.ToList();

            return View(list);
        }

         public IActionResult Contact()
        {
           List<Contact> list = _context.Contacts.ToList();
            return View(list);
        }

         public IActionResult Publish(int Id)
        {   
            var blog = _context.Blogs.Find(Id);
            blog.IsPublish=true;
            _context.Update(blog);
            _context.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Blog()
        {
            ViewBag.Category = _context.Categories.Select(w => 
            new SelectListItem{
                Text = w.Name,
                Value =w.Id.ToString()
            }
            ).ToList();

            return View();
        }
       public async Task<IActionResult> Save(Blog model) {
    if (model != null) {
        if (Request.Form.Files.Count > 0) {
            var file = Request.Form.Files.First();
            string savePath = Path.Combine("C:", "Users", "cetin", "Desktop", "Acun Medya Bitirme Blog", "MyBlogV2", "wwwroot", "assets", "img");
            
            // Ensure the directory exists
            if (!Directory.Exists(savePath)) {
                Directory.CreateDirectory(savePath);
            }

            var fileName = $"{DateTime.Now:MMddHHmmss}{Path.GetExtension(file.FileName)}";
            var fileUrl = Path.Combine(savePath, fileName);

            try {
                using (var fileStream = new FileStream(fileUrl, FileMode.Create)) {
                    await file.CopyToAsync(fileStream);
                }
                model.ImagePath = fileName;
                model.AuthorId = (int)HttpContext.Session.GetInt32("id");

                await _context.AddAsync(model);
                await _context.SaveChangesAsync();
                return Json(new { success = true });
            } catch (Exception ex) {
                // Log the exception and return an error
                Console.WriteLine(ex.Message);
                return Json(new { success = false, error = ex.Message });
            }
        } else {
            return Json(new { success = false, error = "No file uploaded." });
        }
    }
    return Json(new { success = false, error = "Model is null." });
}


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
