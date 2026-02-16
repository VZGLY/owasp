using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;


namespace supersecuremvc.Controllers;

public class Ctf15Controller: Controller
{
    public const string _ctf1Secret = "d^q!bR~mU=DzY/G<9,tZ5j4vWAJex;#L";
    // 32 char secret
    private string Ctf1Flag = "flag{LWKmMkZR2PNrbC8haYVgET4y3wjxSvAp}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf15Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection, SecurityService securityService)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF15");
        _databaseConnection.GenerateCtf16Database("ctf15");
        securityService.SecuredFileDownload = false;
        securityService.SecuredMimeType = false;
    }

    [HttpGet]
    public IActionResult Index()
    {
        // if (Request.Cookies["ctf3"] == null || Request.Cookies["ctf3"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf3");
        // }
        Ctf14ViewModel model = new Ctf14ViewModel();
        return View(model);
    }

    [HttpPost]
    public IActionResult Index(Ctf14ViewModel model)
    {
        // if (Request.Cookies["ctf3"] == null || Request.Cookies["ctf3"] != "flag{YcDmBqsx2dzVHXy6jCP8L7b9uGtwW3n4}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf3");
        // }
        if (model.Username == null || model.Password == null)
        {
            return View(model);
        }

        // clear errors from model (in case other form have errors
        ModelState.Clear();

        UserModel login = _databaseConnection.GetUserByUsername(model.Username);

        if(login == null || login.Password != model.Password)
        {
            ModelState.AddModelError("Username", "Invalid username or password");
            return View(model);
        }

        var token = SecurityUtils.GenerateToken(login, SecurityUtils.GetGenerateSecret(JwtSecretLocation.SecretString, _ctf1Secret));
        Response.Cookies.Append("Authorization", "Bearer " + token);

        if(login.Username == "admin")
        {
            model.IsAdmin = true;
            model.Flag = Ctf1Flag;
            // add the CtfFlag into the cookie
            Response.Cookies.Append("ctf14", Ctf1Flag);
        }

        // redirect to the secure page
        return View(model);
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, Roles = "ROLE_ADMIN")]
    public IActionResult SuperSecurePage()
    {
        Ctf1ViewModel viewModel = new Ctf1ViewModel();
        viewModel.Users = _databaseConnection.GetUsers();

        UserSession session = (UserSession)HttpContext.Items["UserSession"];
        viewModel.Username = session.Username;

        if (session.Roles.Contains("ROLE_ADMIN"))
        {
            viewModel.IsAdmin = true;
            viewModel.Flag = Ctf1Flag;
            // add the CtfFlag into the cookie
            Response.Cookies.Append("ctf15", Ctf1Flag);
        }
        else
        {
            // remove admin from users
            viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        }

        return View(viewModel);
    }
}