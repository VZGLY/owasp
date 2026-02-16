using Microsoft.AspNetCore.Mvc;

namespace supersecuremvc.Controllers;

public class LoginController : Controller
{
    private Logger<LoginController> _logger;

    public LoginController(Logger<LoginController> logger)
    {
        _logger = logger;
    }
}