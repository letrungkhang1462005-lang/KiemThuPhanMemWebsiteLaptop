using Microsoft.AspNetCore.Mvc;

namespace LaptopStore.Web.Controllers;

public class AdminController : Controller
{
    public IActionResult Index() => RedirectToAction(nameof(Products));

    public IActionResult Products() => View();

    public IActionResult Orders() => View();

    public IActionResult Users() => View();
}
