using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class ProductController : Controller
{
    private readonly AppDbContext _context;

    public ProductController(AppDbContext context)
    {
        _context = context;
    }

    // 🔒 LISTADO (READ)
    public IActionResult Index()
    {
        if (HttpContext.Session.GetString("User") == null)
            return RedirectToAction("Login", "Auth");

        var products = _context.Products.ToList();
        return View(products);
    }

    // 🟢 CREATE (GET)
    public IActionResult Create()
    {
        return View();
    }

    // 🟢 CREATE (POST)
    [HttpPost]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
            return View(product);

        _context.Products.Add(product);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // 🟡 EDIT (GET)
    public IActionResult Edit(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
            return NotFound();

        return View(product);
    }

    // 🟡 EDIT (POST)
    [HttpPost]
    public IActionResult Edit(Product product)
    {
        if (!ModelState.IsValid)
            return View(product);

        _context.Products.Update(product);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }

    // 🔴 DELETE
    public IActionResult Delete(int id)
    {
        var product = _context.Products.Find(id);

        if (product == null)
            return NotFound();

        _context.Products.Remove(product);
        _context.SaveChanges();

        return RedirectToAction("Index");
    }
}