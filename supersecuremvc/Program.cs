using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using supersecuremvc.Setup;

/*
 * Ce CTF est une introduction à la sécurité des applications web et au test d'intrusion.
 *
 * Les différents challenge sont les suivants :
 * 1. Mots de passe faible ou par défaut
 * 2. Informations critques exposées dans les commentaires
 * 3. Contournement de protection par user-agent
 * 4. Execution de commandes arbitraires (command injection)
 * 5. Contournement de sécurisation par le header
 * 6. Injection SQL
 * 7. Contournement de sécurisation par IP
 * 8. JWT oublit de vérification de signature
 * 9. JWT secret faible
 * 10. JWT Exposition de données sensibles par Local File Inclusion
 * 11. JWT Key Confusion
 * 12. Injection de script dans le backend et execution par injection de commande
 * 13. Contournement de la protection par mime-type
 * 14. XSS
 * 15. XSS (avec protection)
 * 16. CSRF
 * 17. JWT exploitation du kid (file)
 * 18. JWT exploitation du kid (sql)
 * 19. Contournement de la protection par CSP TODO : https://book.hacktricks.xyz/fr/pentesting-web/content-security-policy-csp-bypass
 * 20. SSRF Exemple :
 * Une URL comme http://example.com/fetch?url=http://localhost/admin
 * peut permettre à l'attaquant d'accéder à une interface d'administration interne.
 * 
 */

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Activer l'authentification (optionnel selon vos besoins)
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = "Bearer";
    options.DefaultChallengeScheme = "Bearer";
});

// Ajouter le middleware d'autorisation
builder.Services.AddAuthorization();
builder.WebHost.ConfigureKestrel(serverOptions =>
{
    serverOptions.ListenAnyIP(5184);
});

builder.Services.AddSingleton<DatabaseConnection>();
builder.Services.AddSingleton<SecurityService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    // app.UseExceptionHandler("/Home/Error");
    // // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    // app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// app.Use(async (context, next) =>
// {
//     var token = context.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
//     if (!SecuritySetup.ValidateToken(token))
//     {
//         context.Response.StatusCode = 401;
//         await context.Response.WriteAsync("Invalid token");
//         return;
//     }
//     await next();
// });

app.Run();