using Microsoft.AspNetCore.Mvc;
using Encuesta_MVC.Models;

[Route("api/[controller]")]
[ApiController]
public class AuthApiController : ControllerBase
{
    private readonly EncuestasDBContext _context;

    public AuthApiController(EncuestasDBContext context)
    {
        _context = context;
    }

    // POST: api/AuthApi/login
    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest request)
    {
        if (string.IsNullOrEmpty(request.Email) ||
            string.IsNullOrEmpty(request.Password))
        {
            return BadRequest(new { mensaje = "Email y password son requeridos" });
        }

        var usuario = _context.Usuarios
            .FirstOrDefault(u =>
                u.Email == request.Email &&
                u.Password == request.Password);

        if (usuario == null)
        {
            return Ok(new
            {
                exito = false,
                mensaje = "Credenciales inválidas",
                nombre = "",
                email = ""
            });
        }

        // Crear cookie segura ANTES del return
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = false,
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(8)
        };

        Response.Cookies.Append("sesion_encuesta",
            usuario.Email, cookieOptions);

        return Ok(new
        {
            exito = true,
            mensaje = "Login exitoso",
            nombre = usuario.Nombre,
            email = usuario.Email
        });
    }

    // POST: api/AuthApi/logout
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        Response.Cookies.Delete("sesion_encuesta");
        return Ok(new { mensaje = "Sesión cerrada" });
    }

    // GET: api/AuthApi/verificar
    [HttpGet("verificar")]
    public IActionResult Verificar()
    {
        var cookie = Request.Cookies["sesion_encuesta"];
        if (string.IsNullOrEmpty(cookie))
        {
            return Ok(new
            {
                exito = false,
                mensaje = "Sin sesión activa"
            });
        }

        var usuario = _context.Usuarios
            .FirstOrDefault(u => u.Email == cookie);

        if (usuario == null)
        {
            return Ok(new
            {
                exito = false,
                mensaje = "Sesión inválida"
            });
        }

        return Ok(new
        {
            exito = true,
            mensaje = "Sesión activa",
            nombre = usuario.Nombre,
            email = usuario.Email
        });
    }
}
