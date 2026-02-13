using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyBlogV2.Models;

namespace MyBlogV2.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly BlogContext _context;
    public HomeController(ILogger<HomeController> logger , BlogContext context)
    {
        _logger = logger;
        _context = context;
    }

  public IActionResult Index()
{
    // Blogları ve ilişkili yazarları tek bir sorguda çekmek için Include kullanıyoruz
    var list = _context.Blogs
                       .Include(b => b.Author) // Author ile ilişkili verileri getir
                       .ToList();

    return View(list); // Blog listesi ve yazar bilgilerini view'e gönder
}
  public IActionResult Post(int id)
{
    var blog = _context.Blogs
                       .Include(b => b.Author) // Author bilgisini dahil ediyor
                       .FirstOrDefault(b => b.Id == id);

    if (blog == null)
    {
        return NotFound(); // Blog bulunamazsa 404 döner
    }

    // Resim dosya yolunu img klasörüne göre ayarlıyoruz
    blog.ImagePath = "/assets/img/" + blog.ImagePath;

    return View(blog);
}

 public IActionResult About()
    {
        return View();
    }


[HttpGet]
    public IActionResult Contact()
    {
        return View();
    }
  
    [HttpPost]
    public IActionResult Contact(Contact contact)
    {
        if (ModelState.IsValid)
        {
            _context.Contacts.Add(contact);
            _context.SaveChanges();
            return RedirectToAction("Index", "Home"); // Başarılı işlem sonrası yönlendirme
        }
        return View(contact); // Hatalıysa formu tekrar göster
    }
        
    

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
