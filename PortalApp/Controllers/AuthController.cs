using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using PortalApp.Models;
using PortalApp.Services;
using PortalApp.Repositories;


namespace PortalApp.Controllers;

public class AuthController : Controller
{
    private readonly IRegisterServices _registerServices;

    public AuthController(IRegisterServices registerServices)
    {
        _registerServices = registerServices;
    }


    [HttpGet]

    public IActionResult Login()
    {
        return View();
    }

   [HttpPost]
public async Task<IActionResult> Login(AuthLogin model, CancellationToken cancellationToken)
{
    var user = await _registerServices.GetByUserNameRegisterAsync(
        model.username, cancellationToken);

    if (user == null || user.password != model.password)
    {
        ViewBag.Message = "Invalid username or password.";
        return View(model);
    }
    else
    {
        return RedirectToAction("Index", "Dashboard");
    }
}
    [HttpGet]
    public async Task<IActionResult> Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(Register model, CancellationToken cancellationToken)
    {
        Register registerExists = await _registerServices.GetByUserNameRegisterAsync(model.username, cancellationToken);
        if (registerExists != null)
        {
            ViewBag.Mesage = "Plaese Change your username and passwaord";
            return View();
        }
        else
        {
            await _registerServices.CreateAsync(model, cancellationToken);
            return RedirectToAction("Login");
        }

    }





    public IActionResult Logout()
    {
        return this.RedirectToAction("Login");
    }
}