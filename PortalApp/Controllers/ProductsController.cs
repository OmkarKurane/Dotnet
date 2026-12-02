using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;

namespace PortalApp.Controllers;

public class ProductsController : Controller
{
    public IActionResult Index()
    {
        Catalog theCatalog = new Catalog();
        Product p=theCatalog[0];
        Console.WriteLine(p.Title+" "+p.Stock);
        theCatalog[1].Title="New Smartphone";
         Console.WriteLine("Product Title={0}",theCatalog[1].Title+" "+theCatalog[1].Stock);
        //return View();
        return Json(theCatalog.products);
    }
}