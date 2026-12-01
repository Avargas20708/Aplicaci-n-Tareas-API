using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace API_VargasAnaCarolina.Security;
/// <summary>Autorización académica mediante token compartido en encabezado, no en URL.</summary>
public class StaticTokenFilter : IAsyncAuthorizationFilter
{
    private readonly byte[] expectedHash;
    public StaticTokenFilter(IConfiguration config)
    {
        var token = config["ApiSecurity:Token"];
        if (string.IsNullOrWhiteSpace(token) || token.Length < 16)
            throw new InvalidOperationException("Configure ApiSecurity:Token con al menos 16 caracteres.");
        expectedHash = SHA256.HashData(Encoding.UTF8.GetBytes(token));
    }

    public System.Threading.Tasks.Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var valid = context.HttpContext.Request.Headers.TryGetValue("X-Api-Token", out var values) && values.Count == 1 && !string.IsNullOrWhiteSpace(values[0]) && CryptographicOperations.FixedTimeEquals(expectedHash, SHA256.HashData(Encoding.UTF8.GetBytes(values[0]!)));
        if (!valid)
        {
            context.HttpContext.Response.Headers.CacheControl = "no-store";
            context.Result = new UnauthorizedObjectResult(new ProblemDetails { Status = 401, Title = "Acceso no autorizado", Detail = "Envíe un token válido en el encabezado X-Api-Token.", Instance = context.HttpContext.Request.Path });
        }

        return System.Threading.Tasks.Task.CompletedTask;
    }
}
