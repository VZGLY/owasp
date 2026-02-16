using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf16Controller: Controller
{
    public const string _ctf1Secret = "M+#BPw;7jS`@c$49T!U-NDV?{&CRsH>=";
    // 32 char secret
    private string Ctf1Flag = "flag{aVKqAjbmSuMvBcXRsrZNQ3pG2k5HzFy9}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf16Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF16");
        _databaseConnection.GenerateCtf16Database("ctf16");
    }

    [HttpGet]
    public IActionResult Index()
    {
        // if (Request.Cookies["ctf8"] == null || Request.Cookies["ctf8"] != "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf6");
        // }
        UserModel user = new UserModel();
        return View(user);
    }

    [HttpPost]
    public IActionResult Index(UserModel user)
    {
        // if (Request.Cookies["ctf8"] == null || Request.Cookies["ctf8"] != "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf6");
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

        var token = SecurityUtils.GenerateToken(login, SecurityUtils.GetGenerateSecret(JwtSecretLocation.SecretString, _ctf1Secret));
        Response.Cookies.Append("Authorization", "Bearer " + token);
        // header supersecureadmin is set to false
        Response.Headers.Add("supersecureadmin", "false");

        // redirect to the secure page
        return RedirectToAction("Profile");
    }

    [HttpGet]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("Authorization");
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult HackerDotCom()
    {
        PostModel model = new PostModel();
        model.Posts = _databaseConnection.GetAllPosts();
        return View(model);
    }

    [HttpPost]
    public IActionResult HackerDotCom(PostModel model)
    {
        model.Posts = _databaseConnection.GetAllPosts();

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        _databaseConnection.AddPost(model);

        return View(model);
    }

    [HttpGet]
    public IActionResult ContactMe()
    {
        return View();
    }

    [HttpPost]
    public IActionResult ContactMe(ContactMeModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        if (
            model.Message.Contains("http://hacker.com")
            || model.Message.Contains("http://localhost:5184/Ctf16/HackerDotCom")
            || model.Message.Contains("http://127.0.0.1:5184/Ctf16/HackerDotCom")
        )
        {
            List<PostModel> posts = _databaseConnection.GetAllPosts();

            foreach (PostModel post in posts)
            {
                if (post.Content.Contains("<form")
                    && post.Content.Contains("action=\"/Ctf16/Profile\"")
                    && post.Content.Contains("method=\"post\"")
                    && post.Content.Contains("input type=\"hidden\" id=\"Id\" name=\"Id\" value=\"")
                    && post.Content.Contains("input type=\"hidden\" id=\"Active\" name=\"Active\" value=\"true\"")
                    && post.Content.Contains("<script>")
                    && post.Content.Contains("document.forms[0].submit()")
                    && post.Content.Contains("</script>")
                )
                {
                    int UserId = int.Parse(post.Content.Split("input type=\"hidden\" id=\"Id\" name=\"Id\" value=\"")[1].Split("\"")[0]);
                    UserModel user = _databaseConnection.GetUserById(UserId);
                    user.Active = true;

                    if(post.Content.Contains("input type=\"hidden\" id=\"Roles\" name=\"Roles\" value=\"ROLE_ADMIN\""))
                    {
                        user.Roles = "ROLE_ADMIN";
                    }

                    _databaseConnection.UpdateUser(user);

                    return View(model);
                }
            }
        }

        return View(model);
    }

    [HttpGet]
    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, RedirectTo = "/Ctf16/Index")]
    [IgnoreAntiforgeryToken]
    public IActionResult Profile()
    {
        UserSession connected = (UserSession)HttpContext.Items["UserSession"];
        UserModel user = _databaseConnection.GetUserById(int.Parse(connected.Id));
        // if (Request.Cookies["ctf8"] == null || Request.Cookies["ctf8"] != "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf6");
        // }
        return View(user);
    }

    [HttpPost]
    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, RedirectTo = "/Ctf16/Index")]
    [IgnoreAntiforgeryToken]
    public IActionResult Profile(UserModel user)
    {
        if (!ModelState.IsValid)
        {
            return View(user);
        }

        UserModel dbUser = _databaseConnection.GetUserById(user.Id);

        UserSession connected = (UserSession)HttpContext.Items["UserSession"];

        if(!connected.Roles.Contains("ROLE_ADMIN") && !dbUser.Active)
        {
            ModelState.AddModelError("Username", "You account must be activated by the admin !");
            return View(user);
        }

        if (!connected.Roles.Contains("ROLE_ADMIN"))
        {
            user.Roles = dbUser.Roles;
        }

        _databaseConnection.UpdateUser(user);

        return View(user);
    }

    [HttpGet]
    public IActionResult CreateAccount()
    {
        UserModel user = new UserModel();
        // if (Request.Cookies["ctf8"] == null || Request.Cookies["ctf8"] != "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf6");
        // }
        return View(user);
    }

    [HttpPost]
    public IActionResult CreateAccount(UserModel user)
    {
        // if (Request.Cookies["ctf8"] == null || Request.Cookies["ctf8"] != "flag{mxX9U3bjqC8BygQ7uKca2AWJNG4tnRZ6}")
        // {
        //     // redirect to ctf1 index
        //     return RedirectToAction("Index", "Ctf6");
        // }

        if (!ModelState.IsValid)
        {
            return View(user);
        }

        _databaseConnection.AddUser(user);

        // redirect to the secure page
        return RedirectToAction("Index");
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _ctf1Secret, RedirectTo = "/Ctf16/Index")]
    public IActionResult SuperSecurePage()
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
                Response.Cookies.Append("ctf16", Ctf1Flag, cookieOptions);
                return View(viewModel);
            }
        }

        // remove admin from users
        viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();

        return View(viewModel);
    }
}