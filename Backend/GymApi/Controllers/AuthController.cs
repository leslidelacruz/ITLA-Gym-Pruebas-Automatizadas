using GymApi.Data;
using GymApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly GymContext _db;

    public AuthController(GymContext db) => _db = db;

    public record SolicitudLogin(string Usuario, string Clave);

    [HttpPost("login")]
    public async Task<IActionResult> Login(SolicitudLogin solicitud)
    {
        if (string.IsNullOrWhiteSpace(solicitud?.Usuario) || string.IsNullOrEmpty(solicitud.Clave))
            return BadRequest(new { mensaje = "Escribe el usuario y la contraseña." });

        var nombre = solicitud.Usuario.Trim();
        var hash = Seguridad.Hash(solicitud.Clave);
        var usuario = await _db.Set<Usuario>()
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombre && u.ClaveHash == hash);

        if (usuario == null)
            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });

        return Ok(new { usuario = usuario.NombreUsuario });
    }
}
