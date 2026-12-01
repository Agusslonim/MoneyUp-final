using System.Security.Claims;
namespace MoneyUp.Infrastructure;
public sealed class UsuarioActual(IHttpContextAccessor contexto)
{
    public int Id => int.Parse(contexto.HttpContext!.User.FindFirstValue(ClaimTypes.NameIdentifier)!);
}
