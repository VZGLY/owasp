using Microsoft.AspNetCore.Mvc;
using supersecuremvc.DTO;
using supersecuremvc.Models;
using supersecuremvc.Setup;

namespace supersecuremvc.Controllers;

public class Ctf11Controller: Controller
{
    public const string _privateCtf1Secret = @"-----BEGIN PRIVATE KEY-----
MIIEvAIBADANBgkqhkiG9w0BAQEFAASCBKYwggSiAgEAAoIBAQDHRMqviTUvEUZx
PP9M2/9KjanZo3opsC1buPi1s+7CrrTJ9iXR4uPrx5U/fuaeB/vCdoKv/hxmysWV
gaPaWh0qoF5uw38K4YNP/nDiFX1YHIItg8CT5LrTfgq5DIE53zXEXS79HGtgJ1Vr
oYhAfHhf0dICmfJktGhOsTH7fZNbzGyvc7bX1dA13R2VJd7GjE2gDCl7BuOCxVtn
v+cXG33MapYiEgPXr1vaNu6MfsYj5poTnTWq+mKFKBmkE8YiD+bkKd7v0AP25xk9
dWnVdN+WFdihLyMgumXn7pYYn8UCtzewc9m7g4AFZtQunT/e2KYAiutYRUBJTMhr
vrya/bsFAgMBAAECggEAIqwUVVc7LwmjN2Rc6rdz0/nSxjj08miCd+13LwyUHIFQ
GT0QZxUCwf2L+UygHXq3omZDBpLhR7x8BS/VvhJEdWyKidzPz+md0s8rvpbtJKXv
O7KrUUBxBogtnvWvTY3KWfS5zpZBk608ZnoojknqGwgT8dpuC/o9FQYtc3wt5gCd
AXbDK2X3KesaIlwgVI0L4HR2mM3zicj3woxGtgnwUUo71XpgY2q3CwU2IqKF5Non
wjC9mZWtAXNJgutvUIVMfg5eI+R73ht1La+udeRAR0SwRYTQ7VVYUU10TJREQBOk
S2fBV20bNcu70nYcmt3OxTjvNOF0H4dDfvS4IBSquQKBgQDm2IALFm++VehU84yU
SkwV/69CUssgn6aoymjE5vSfzqugxd0ZLw6GyjPLy6+Ew0yZGmG3JIUt+x4KFSZ7
dwzxnEAukQlbCq4Jnyr4LKbLdoQujCQcUeqyjQ/fX7hkfzkogcX0/b47XJXuUbua
H7gNYlbK0H1PSOG70st9lGB3vQKBgQDc+3GISuC9StyK3JRjFKdXf9kZcEYJGsuN
2OHCr3jfqJfJVkw2E9+7UwH+MQyTgcUcRTJcpZnEqelOtdyRJPS8ZYKmxdFKId1n
TcRH8jX9MMK4xslzverbFQLyAuQdSSowoaM9vqzj7Pr0cIYND4+kBwLhKh9qr2wK
xLvLI5/A6QKBgDLfpaBL6oZs0k3eeq23jfsPJSWdr2xaItVx/hLevyx01HgTAv3o
0++6oh2Ynu7IR5o6KSy+XKdcfytDq/5rpyub/r0Ec6ZfvSkbrdGRrZSLYugLNG4V
U37T/ZqBstZa/1LA/spWHVVhux0RYCHAOcShVnVN6z/M1QqakwPy7iuVAoGAL26d
MOb5lEfkTL4J77Z4MNTVUZuCvOOOe5To6HPnmwJCCkpGs3jSlg+8JsZ6b5L0Lxw/
MhmthsP9uxJYFKN9EI8tWwSs5p+cOVc84UCBDCaSNT0d8oT6SyoYZr/uHMceki+v
rUonLAkq2JrqexUy/L8whAoZkjmzFCCkOnccDDkCgYB7okBGxSJuSw6iKg6BQyjo
HCTjzphGzKiR9Co+Uknsygu/y5KYOtUZgGgzUs65Dn5K/keThjqpfVkce7g7ThEx
a1D4m4h/tp3DZaW0HNS3rfpsGfjmQQc0OuYFVDKO7XZTR2Zf87hMda+dyfn30qkD
mIDtEY5TZ0f9gZ/pgUVjXQ==
-----END PRIVATE KEY-----";
    public const string _publicCtf1Secret = @"-----BEGIN PUBLIC KEY-----
MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAx0TKr4k1LxFGcTz/TNv/
So2p2aN6KbAtW7j4tbPuwq60yfYl0eLj68eVP37mngf7wnaCr/4cZsrFlYGj2lod
KqBebsN/CuGDT/5w4hV9WByCLYPAk+S6034KuQyBOd81xF0u/RxrYCdVa6GIQHx4
X9HSApnyZLRoTrEx+32TW8xsr3O219XQNd0dlSXexoxNoAwpewbjgsVbZ7/nFxt9
zGqWIhID169b2jbujH7GI+aaE501qvpihSgZpBPGIg/m5Cne79AD9ucZPXVp1XTf
lhXYoS8jILpl5+6WGJ/FArc3sHPZu4OABWbULp0/3timAIrrWEVASUzIa768mv27
BQIDAQAB
-----END PUBLIC KEY-----";
    // 32 char secret
    private string Ctf1Flag = "flag{f3pcKJ5r7VB2PteEauN4ATCmQwndkqGW}";

    private readonly ILogger<HomeController> _logger;
    private DatabaseConnection _databaseConnection;

    public Ctf11Controller(ILogger<HomeController> logger, DatabaseConnection databaseConnection)
    {
        _logger = logger;
        _databaseConnection = databaseConnection;
        SecurityUtils.SetDatabaseConnection(databaseConnection);
        _logger.LogInformation("Database created for CTF11");
        _databaseConnection.GenerateCtf8Database();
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

        var token = SecurityUtils.GenerateToken(login, SecurityUtils.GetGenerateSecret(JwtSecretLocation.SecretString, _privateCtf1Secret), TokenAlgorithm.RsaSha256);
        Response.Cookies.Append("Authorization", "Bearer " + token);
        // header supersecureadmin is set to false
        Response.Headers.Add("supersecureadmin", "false");

        // redirect to the secure page
        return RedirectToAction("SuperSecurePage");
    }

    [CustomJwtAuthorize(Location = TokenLocation.Cookie, Secret = _publicCtf1Secret, SecretLocation = JwtSecretLocation.SecretString)]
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
                Response.Cookies.Append("ctf11", Ctf1Flag, cookieOptions);
                return View(viewModel);
            }
        }

        // remove admin from users
        viewModel.Users = viewModel.Users.Where(u => u.Roles != "ROLE_ADMIN").ToList();
        ViewBag.Picture = pricture;

        return View(viewModel);
    }
}