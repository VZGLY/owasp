using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using supersecuremvc.DTO;

namespace supersecuremvc.Setup;

public enum TokenLocation
{
    Header,
    Cookie
}

public enum TokenAlgorithm
{
    HmacSha256,
    RsaSha256
}

public enum JwtSecretLocation
{
    SecretString,
    SecretFile,
    KID_FILE,
    KID_DATABASE,
}

public class CustomJwtAuthorizeAttribute: Attribute, IAuthorizationFilter
{
    public string Secret { get; set; }
    public string Roles { get; set; }
    public TokenAlgorithm Algorithm { get; set; } = TokenAlgorithm.HmacSha256;
    public TokenLocation Location { get; set; }
    public JwtSecretLocation SecretLocation { get; set; } = JwtSecretLocation.SecretString;
    public bool UserAgentCheck { get; set; } = false;
    public bool DontCheckSignature { get; set; } = false;
    public string RedirectTo { get; set; } = null;

    public void OnAuthorization(AuthorizationFilterContext context)
    {
        string token;
        if (Location == TokenLocation.Header)
        {
            token = context.HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");
        } else if (Location == TokenLocation.Cookie)
        {
            token = context.HttpContext.Request.Cookies["Authorization"].ToString().Replace("Bearer ", "");
        }
        else
        {
            context.Result = new ForbidResult();
            return;
        }

        if (UserAgentCheck)
        {
            Roles = "ROLE_ADMIN";
        }

        string SecretToUse = SecurityUtils.GetValidateSecret(token, SecretLocation, Secret);

        if (!SecurityUtils.ValidateToken(token, SecretToUse) && !DontCheckSignature)
        {
            if(RedirectTo != null)
            {
                context.Result = new RedirectResult(RedirectTo);
                return;
            }
            context.Result = new ForbidResult();
        }

        UserSession session = SecurityUtils.GetClaimsFromToken(token);

        // To be sure the session should NOT use the values from the token but the one from the database
        if (Roles != null && !session.Roles.Contains(Roles))
        {
            context.Result = new ForbidResult();
        }

        if(Roles == "ROLE_ADMIN" && UserAgentCheck)
        {
            if(context.HttpContext.Request.Headers["User-Agent"] != "admin")
            {
                context.Result = new ForbidResult("Vous n'êtes pas autorisé j'ai sécurisé cette page ! il faut que vous soyez admin et que vous utilisiez le navigateur admin !!");
            }
        }

        // add the user session to the context
        context.HttpContext.Items["UserSession"] = session;
    }
}