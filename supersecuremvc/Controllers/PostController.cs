using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class PostController: Controller
{
    private DatabaseConnection _databaseConnection;

    public PostController(DatabaseConnection databaseConnection)
    {
        _databaseConnection = databaseConnection;
    }

    [HttpGet]
    public IActionResult GetPosts()
    {
        return Ok(_databaseConnection.GetAllPosts());
    }

    [HttpPost]
    public IActionResult AddPost([FromBody] PostModel post)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (HttpContext.Items["UserSession"] != null)
        {
            UserSession user = Request.HttpContext.Items["UserSession"] as UserSession;
            post.Author = user.Username;
        }

        _databaseConnection.AddPost(post);

        // check if the post contains this regex /<img\s*.*onerror=\"alert(.*)\".*\/?>/gm
        if (Regex.IsMatch(post.Content, "<img\\s*.*onerror=\"alert(.*)\".*\\/?>", RegexOptions.IgnoreCase))
        {
            return Ok("flag{LWKmMkZR2PNrbC8haYVgET4y3wjxSvAp}");
        }

        return Ok("");
    }

}