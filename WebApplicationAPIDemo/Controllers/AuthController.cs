using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using WebApplicationAPIDemo.DAL.Service;
using WebApplicationAPIDemo.Model;
using System;

namespace WebApplicationAPIDemo.Controllers
{
    [EnableCors]
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // ==========================================
        // ENDPOINT DE LOGIN
        // ==========================================
        [HttpPost("login")]
        public IActionResult Login([FromBody] User loginData)
        {
            var authService = new AuthService();
            var user = authService.Login(loginData.Username, loginData.PasswordHash);

            if (user != null) return Ok(user);
            return Unauthorized(new { message = "Usuario o contraseña incorrectos." });
        }

        // ==========================================
        // ENDPOINT DE REGISTRO (¡ESTE ES EL QUE FALTABA!)
        // ==========================================
        [HttpPost("register")]
        public IActionResult Register([FromBody] User registerData)
        {
            var authService = new AuthService();

            try
            {
                // Llamamos a la función Register de tu AuthService
                var newUser = authService.Register(registerData.Username, registerData.PasswordHash);
                return Ok(newUser);
            }
            catch (Exception ex)
            {
                // Si la BDD da error de UNIQUE, es que el usuario ya existe
                if (ex.Message.Contains("UNIQUE") || ex.Message.Contains("constraint"))
                {
                    return Conflict(new { message = "El nombre de usuario ya está en uso." }); // Error 409
                }

                return BadRequest(new { message = "Error al registrar: " + ex.Message }); // Error 400
            }
        }
    }
}