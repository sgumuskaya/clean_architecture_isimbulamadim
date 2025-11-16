using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;

namespace Core.Authorization;

public static class AuthenticationExtension
{
    public static IServiceCollection ConfigureAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        return services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            var key = Encoding.ASCII.GetBytes(configuration["Jwt:Key"]);
            key = key.Length >= 32 ? key : key.Concat(new byte[32 - key.Length]).ToArray();
            options.TokenValidationParameters = new()
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidateAudience = true,
                LogValidationExceptions = true,
                ValidAudience = configuration["Jwt:Audience"],
                ValidIssuer = configuration["Jwt:Issuer"],
                // set clockskew to zero so tokens expire exactly at token expiration time (instead of 5 minutes later)
                ClockSkew = TimeSpan.Zero
            };
            options.RequireHttpsMetadata = false;
            options.IncludeErrorDetails = true;
        }).Services
        .AddAuthorization(options =>
        {
            options.DefaultPolicy = new AuthorizationPolicyBuilder().AddDefaultPolicy().Build();
        });
    }

    private static AuthorizationPolicyBuilder AddDefaultPolicy(this AuthorizationPolicyBuilder policy) =>
        policy.RequireClaim(ClaimTypes.NameIdentifier);
    //.RequireClaim(ClaimTypes.Role, Enum.GetValues(typeof(UserRoles)).Cast<UserRoles>().Select(x => x.ToString()));

    public static UserClaims ExtractClaims(this IEnumerable<Claim> claims)
    {
        var enumerable = claims.ToList();
        var email = enumerable.Where(x => x.Type == ClaimTypes.NameIdentifier).Select(x => x.Value).FirstOrDefault();
        var role = enumerable.Where(x => x.Type == ClaimTypes.Role).Select(x => (UserRoles)Enum.Parse(typeof(UserRoles), x.Value, true)).FirstOrDefault();

        return new(email, role, null);
    }

    public static UserClaims ExtractClaims(this ClaimsPrincipal user) => user.Claims.ExtractClaims();
}