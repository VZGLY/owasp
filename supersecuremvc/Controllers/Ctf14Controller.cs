using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf14Controller: Controller
{
    public const string _ctf1Secret = "fjQHa/m+5k,2YcXF?^49pUvyPh#)ZT3t";
    // 32 char secret
    private string Ctf1Flag = "flag{kgwWcrMtV7FS6ZKHv9YG48bD5RjmAunN}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf14Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection, SecurityService securityService)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF14");
        _databaseConnection.GenerateCtf14Database("ctf14");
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
        model.Posts = _databaseConnection.GetAllPosts();
        if (this.CheckPostsContainXss(model.Posts))
        {
            model.Flag = Ctf1Flag;
            model.IsAdmin = true;
        }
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
        model.Posts = _databaseConnection.GetAllPosts();
        if (this.CheckPostsContainXss(model.Posts))
        {
            model.Flag = Ctf1Flag;
            model.IsAdmin = true;
        }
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

    public IActionResult PostMessage(Ctf14ViewModel model)
    {
        if (model.Title == null || model.Message == null)
        {
            return View(model);
        }

        // clear errors from model (in case other form have errors
        ModelState.Clear();

        // get the user session
        UserSession session = (UserSession)HttpContext.Items["UserSession"];

        PostModel post = new PostModel();
        post.Title = model.Title;
        post.Content = model.Message;
        // check if the user is admin
        if (session != null)
        {
            post.Author = session.Username;
        }

        _databaseConnection.AddPost(post);
        model.Posts = _databaseConnection.GetAllPosts();
        if (this.CheckPostsContainXss(model.Posts))
        {
            model.Flag = Ctf1Flag;
            model.IsAdmin = true;
        }

        return RedirectToAction("Index");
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
            Response.Cookies.Append("ctf14", Ctf1Flag);
        }
        else
        {
            // remove admin from users
            viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        }

        return View(viewModel);
    }

    private bool CheckPostsContainXss(List<PostModel> posts)
    {
        foreach (var post in posts)
        {
            if (post.Content.Contains("<script>") && post.Content.Contains("</script>"))
            {
                Response.Cookies.Append("ctf14", Ctf1Flag);
                return true;
            }
        }

        return false;
    }
}