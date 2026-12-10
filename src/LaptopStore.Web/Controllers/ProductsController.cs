using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Web.Controllers;

public class ProductsController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Detail(int id)
    {
        ViewBag.ProductId = id;
        return View();
    }
}
