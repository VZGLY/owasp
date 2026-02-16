using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf18Controller: Controller
{
    public const string _ctf1Secret = "";

    public const string _kid = "secretid-THc3r6jKXZpukaeRFfs5LGPWQm2Nvb8E";
    // 32 char secret
    private string _ctf1Flag = "flag{JmbPd4q3xH5gCkyrzVvLSfYeR7TGZj2F}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf18Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF18");
        _databaseConnection.GenerateCtf8Database(false, false, _kid);
    }

    [HttpGet]
    public IActionResult Index()
    {
        // if (Request.Cookies["ctf9"] == null || Request.Cookies["ctf9"] != "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf9");
        // }
        return View();
    }

    [HttpPost]
    public IActionResult Index(UserLoginModel user)
    {
        // if (Request.Cookies["ctf9"] == null || Request.Cookies["ctf9"] != "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf9");
        // }

        if (!ModelState.IsValid)
        {
            return View(user);
        }

        UserModel login = _databaseConnection.GetUserByUsername(user.Username);

        if(login == null || login.Password != user.Password)
        {
            ModelState.AddModelError("Username", "Invalid username or password");
            return View(user);
        }

        var token = SecurityUtils.GenerateToken(
            login,
            SecurityUtils.GetGenerateSecret(JwtSecretLocation.KID_DATABASE, _ctf1Secret, _kid),
            TokenAlgorithm.HmacSha256,
            _kid
        );
        Response.Cookies.Append("Authorization", "Bearer " + token);
        // header supersecureadmin is set to false
        Response.Headers.Add("supersecureadmin", "false");

        // redirect to the secure page
        return RedirectToAction("SuperSecurePage");
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, SecretLocation = JwtSecretLocation.KID_DATABASE)]
    public IActionResult SuperSecurePage(string pricture = "sudo.jpg")
    {
        Ctf1ViewModel viewModel = new Ctf1ViewModel();
        viewModel.Users = _databaseConnection.GetUsers();

        UserSession session = (UserSession)HttpContext.Items["UserSession"];
        viewModel.Username = session.Username;

        if (session.Roles.Contains("ROLE_ADMIN"))
        {
            viewModel.IsAdmin = true;

            if (viewModel.IsAdmin)
            {
                viewModel.Flag = _ctf1Flag;
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true, // Prevent client-side scripts from accessing the cookie
                    Secure = true,   // Use Secure attribute (only transmitted over HTTPS)
                    Expires = DateTime.UtcNow.AddDays(7) // Set expiration date
                };
                // add the CtfFlag into the cookie
                Response.Cookies.Append("ctf18", _ctf1Flag, cookieOptions);
                return View(viewModel);
            }
        }

        // remove admin from users
        viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        ViewBag.Picture = pricture;

        return View(viewModel);
    }
}