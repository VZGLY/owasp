using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using supersecuremvc.DTO;
using supersecuremvc.Models;

namespace supersecuremvc.Setup;

public class SecurityUtils
{
    private static DatabaseConnection _databaseConnection;

    public static void SetDatabaseConnection(DatabaseConnection databaseConnection)
    {
        _databaseConnection = databaseConnection;
    }

    public static string GetGenerateSecret(JwtSecretLocation location, string secret, string kid = null)
    {
        if (location == JwtSecretLocation.SecretFile)
        {
            return System.IO.File.ReadAllText(secret + "/private_key.pem");
        }

        if(location == JwtSecretLocation.KID_FILE || location == JwtSecretLocation.KID_DATABASE)
        {
            switch (location)
            {
                case JwtSecretLocation.KID_FILE:
                    return System.IO.File.ReadAllText(secret + "/" + kid);
                case JwtSecretLocation.KID_DATABASE:
                    return _databaseConnection.GetTokenSecret(kid);
            }
        }

        if (location == JwtSecretLocation.SecretString && secret.Length < 32)
        {
            // pad the secret
            // return secret.PadRight(32, '0');
        }

        return secret;
    }

    public static string GetValidateSecret(string token, JwtSecretLocation location, string secret)
    {
        if (location == JwtSecretLocation.SecretFile)
        {
            return System.IO.File.ReadAllText(secret + "/public_key.pem");
        }

        if(location == JwtSecretLocation.KID_FILE || location == JwtSecretLocation.KID_DATABASE)
        {
            // get the token kid
            var handler = new JwtSecurityTokenHandler();
            var tokenS = handler.ReadJwtToken(token);
            var kid = tokenS.Header.Kid;

            switch (location)
            {
                case JwtSecretLocation.KID_FILE:
                    return System.IO.File.ReadAllText(secret + "/" + kid);
                case JwtSecretLocation.KID_DATABASE:
                    return _databaseConnection.GetTokenSecret(kid);
            }
        }

        if (location == JwtSecretLocation.SecretString && secret.Length < 32)
        {
            // pad the secret
            // return secret.PadRight(32, '0');
        }

        return secret;
    }

    public static bool ValidateToken(string token, string secret)
    {
        try
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            // var key = Encoding.ASCII.GetBytes(secret);
            // var parameters = new TokenValidationParameters()
            // {
            //     ValidateIssuer = false,
            //     ValidateAudience = false,
            //     IssuerSigningKey = new WeakSymmetricSecurityKey(key)
            // };
            // SecurityToken securityToken;
            // var principal = tokenHandler.ValidateToken(token, parameters, out securityToken);
            // var jwtSecurityToken = securityToken as JwtSecurityToken;
            // if (jwtSecurityToken == null || !jwtSecurityToken.Header.Alg.Equals(SecurityAlgorithms.HmacSha256, StringComparison.InvariantCultureIgnoreCase))
            //     throw new SecurityTokenException("Invalid token");
            var decodedToken = tokenHandler.ReadJwtToken(token);
            var header = decodedToken.Header;
            // in a real scenario we would check the algorithm and the token expiration
            var payload = decodedToken.Payload;

            // get algorithm
            var alg = header["alg"];
            // Serialize header and payload to Base64
            var unsignedToken = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(header, payload));
            // remove trailing "."
            unsignedToken = unsignedToken.Substring(0, unsignedToken.Length - 1);

            // These values come directly from the token, we should never trust them
            if (alg.Equals("HS256"))
            {
                // Compute HMACSHA256 signature with the weak key
                using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
                var signature = hmac.ComputeHash(Encoding.UTF8.GetBytes(unsignedToken));
                var signedToken = $"{unsignedToken}.{Base64UrlEncoder.Encode(signature)}";

                return token.Equals(signedToken);
            } else if (alg.Equals("RS256"))
            {
                secret = secret.Replace("-----BEGIN PUBLIC KEY-----", "")
                    .Replace("-----END PUBLIC KEY-----", "")
                    .Replace("\n", "")
                    .Replace("\r", "");
                byte[] publicKey = Convert.FromBase64String(secret);

                // Compute RSA signature with the private key
                var rsa = RSA.Create();
                rsa.ImportSubjectPublicKeyInfo(publicKey, out _);
                return rsa.VerifyData(Encoding.UTF8.GetBytes(unsignedToken),
                    Base64UrlEncoder.DecodeBytes(decodedToken.RawSignature),
                    HashAlgorithmName.SHA256,
                    RSASignaturePadding.Pkcs1);
            }

            return false;
        }
        catch (Exception e)
        {
            // throw e;
            return false;
        }
    }

    public static string GenerateToken(UserModel user, string secret, TokenAlgorithm algorithm = TokenAlgorithm.HmacSha256, string kid = null)
    {
        // Create JWT header
        var header = new JwtHeader
        {
            {"alg", algorithm == TokenAlgorithm.HmacSha256 ? "HS256" : "RS256"},
            {"typ", "JWT"}
        };

        if (kid != null)
        {
            header.Add("kid", kid);
        }

        // Create JWT payload
        var payload = new JwtPayload
        {
            {"nameid", user.Id},
            {"unique_name", user.Username},
            {"role", user.Roles},
            {"exp", new DateTimeOffset(DateTime.UtcNow.AddMinutes(5)).ToUnixTimeSeconds()}
        };

        // Serialize header and payload to Base64
        var unsignedToken = new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(header, payload));
        // remove trailing "."
        unsignedToken = unsignedToken.Substring(0, unsignedToken.Length - 1);
        // var headerBytes = Encoding.UTF8.GetBytes(unsignedToken.Split('1')[0]);
        // var payloadBytes = Encoding.UTF8.GetBytes(unsignedToken.Split('1')[1]);
        // var payloadBytes = Encoding.UTF8.GetBytes(new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(null, payload)));

        // var unsignedToken = $"{Base64UrlEncoder.Encode(headerBytes)}.{Base64UrlEncoder.Encode(payloadBytes)}";

        if (algorithm == TokenAlgorithm.HmacSha256)
        {
            // Compute HMACSHA256 signature with the weak key
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(secret));
            var signature = hmac.ComputeHash(Encoding.UTF8.GetBytes(unsignedToken));
            var signedToken = $"{unsignedToken}.{Base64UrlEncoder.Encode(signature)}";

            return signedToken;
        }
        else
        {
            // convert from pem format to raw pkcs1 format
            secret = secret.Replace("-----BEGIN PRIVATE KEY-----", "")
                .Replace("-----END PRIVATE KEY-----", "")
                .Replace("\n", "")
                .Replace("\r", "");
            byte[] privateKeyBytes = Convert.FromBase64String(secret);
            // Compute RSA signature with the private key
            var rsa = RSA.Create();
            rsa.ImportPkcs8PrivateKey(privateKeyBytes, out _);
            var signature = rsa.SignData(Encoding.UTF8.GetBytes(unsignedToken), HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            var signedToken = $"{unsignedToken}.{Base64UrlEncoder.Encode(signature)}";
            return signedToken;
        }
        // var tokenHandler = new JwtSecurityTokenHandler();
        // var key = Encoding.ASCII.GetBytes(secret);
        // var tokenDescriptor = new SecurityTokenDescriptor
        // {
        //     Subject = new ClaimsIdentity(new Claim[]
        //     {
        //         new Claim(ClaimTypes.NameIdentifier, user.Id),
        //         new Claim(ClaimTypes.Name, user.Username),
        //         new Claim(ClaimTypes.Role, user.Roles)
        //     }),
        //     Expires = DateTime.UtcNow.AddMinutes(5),
        //     SigningCredentials =
        //         new SigningCredentials(new WeakSymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        // };
        //
        // if(kid != null)
        // {
        //     tokenDescriptor.SigningCredentials = new SigningCredentials(new WeakSymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature, kid);
        // }
        //
        // var token = tokenHandler.CreateToken(tokenDescriptor);
        //
        // return tokenHandler.WriteToken(token);
    }


    // In a real application, this would be a database call to get the user
    // we should never trust the data from the token
    public static UserSession GetClaimsFromToken(string jwtToken)
    {
        var handler = new JwtSecurityTokenHandler();
        var token = handler.ReadJwtToken(jwtToken);
        var claims = token.Claims;

        string Id = claims.First(c => c.Type == "nameid").Value!;
        string Name = claims.First(c => c.Type == "unique_name").Value!;
        string Role = claims.First(c => c.Type == "role").Value!;

        return new UserSession(Id, Name, Role);
    }
}