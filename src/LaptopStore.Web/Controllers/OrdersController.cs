using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Web.Controllers;

public class OrdersController : Controller
{
    public IActionResult Index() => View();
}
