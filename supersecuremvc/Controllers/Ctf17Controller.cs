using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf17Controller: Controller
{
    public const string _ctf1Secret = "Data/config";

    public const string _kid = "jwt_secret";
    // 32 char secret
    private string Ctf1Flag = "flag{uWCewTYpnPHNvz5cZ8hmEMKbaRBxs2gk}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf17Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF17");
        _databaseConnection.GenerateCtf8Database(false, true);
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
            SecurityUtils.GetGenerateSecret(JwtSecretLocation.KID_FILE, _ctf1Secret, _kid),
            TokenAlgorithm.HmacSha256,
            _kid
        );
        Response.Cookies.Append("Authorization", "Bearer " + token);
        // header supersecureadmin is set to false
        Response.Headers.Add("supersecureadmin", "false");

        // redirect to the secure page
        return RedirectToAction("SuperSecurePage");
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, SecretLocation = JwtSecretLocation.KID_FILE)]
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
                viewModel.Flag = Ctf1Flag;
                var cookieOptions = new CookieOptions
                {
                    HttpOnly = true, // Prevent client-side scripts from accessing the cookie
                    Secure = true,   // Use Secure attribute (only transmitted over HTTPS)
                    Expires = DateTime.UtcNow.AddDays(7) // Set expiration date
                };
                // add the CtfFlag into the cookie
                Response.Cookies.Append("ctf17", Ctf1Flag, cookieOptions);
                return View(viewModel);
            }
        }

        // remove admin from users
        viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        ViewBag.Picture = pricture;

        return View(viewModel);
    }
}