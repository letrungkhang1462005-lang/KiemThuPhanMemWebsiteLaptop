using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Web.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => View();
}
