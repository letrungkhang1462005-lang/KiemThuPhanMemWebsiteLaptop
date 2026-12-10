using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Web.Controllers;

public class CartController : Controller
{
    public IActionResult Index() => View();

    public IActionResult Checkout() => View();
}
