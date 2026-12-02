using System.Data.Common;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PortalApp.Models;

namespace PortalApp.Controllers;

public class DashboardController : Controller
{
    //Action Methods
  [HttpGet]
    public IActionResult Index()
    {
        return View();
        
    }
}