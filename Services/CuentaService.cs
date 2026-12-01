using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using MoneyUp.Data;
using MoneyUp.Models;
namespace MoneyUp.Services;

public sealed class CuentaService(UsuarioDataService datos)
{
    private readonly PasswordHasher<Usuario> hasher = new();
    public async Task RegistrarAsync(CuentaRegistroViewModel formulario)
    {
        formulario.NombreCompleto = formulario.NombreCompleto.Trim();
        formulario.Email = formulario.Email.Trim();
        if (formulario.NombreCompleto.Length == 0) throw new ValidacionException("NombreCompleto", "Ingresá tu nombre.");
        if (await datos.ExisteEmailAsync(formulario.Email)) throw new ValidacionException("Email", "Ese correo electrónico ya está registrado.");
        var usuario = new Usuario { NombreCompleto = formulario.NombreCompleto, Email = formulario.Email };
        try { await datos.RegistrarAsync(formulario, hasher.HashPassword(usuario, formulario.Contrasena)); }
        catch (SqlException ex) when (ex.Number is 2627 or 2601)
        { throw new ValidacionException("Email", "Ese correo electrónico ya está registrado."); }
    }
    public async Task<Usuario> AutenticarAsync(CuentaLoginViewModel formulario)
    {
        var usuario = await datos.ObtenerPorEmailAsync(formulario.Email.Trim());
        if (usuario is null) throw new ValidacionException("", "El correo o la contraseña son incorrectos.");
        var resultado = hasher.VerifyHashedPassword(usuario, usuario.ContrasenaHash, formulario.Contrasena);
        if (resultado == PasswordVerificationResult.Failed) throw new ValidacionException("", "El correo o la contraseña son incorrectos.");
        if (resultado == PasswordVerificationResult.SuccessRehashNeeded)
            await datos.ActualizarHashAsync(usuario.IdUsuario, hasher.HashPassword(usuario, formulario.Contrasena));
        return usuario;
    }
}
