using ExoApi.Data;
using ExoApi.DTOs;
using ExoApi.Models;
using ExoApi.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext context, ITokenService tokenService, IConfiguration configuration) : ControllerBase
{
    /// <summary>Cria uma conta comum. O perfil Admin é provisionado por variável de ambiente.</summary>
    [HttpPost("registrar")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Registrar(RegistroDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        if (await context.Usuarios.AnyAsync(u => u.Email == email))
            return Conflict(new { mensagem = "Este e-mail já está cadastrado." });

        var usuario = new Usuario
        {
            Nome = dto.Nome.Trim(),
            Email = email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(dto.Senha),
            Perfil = "User"
        };
        context.Usuarios.Add(usuario);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(Registrar), new { id = usuario.Id },
            new { usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil });
    }

    /// <summary>Autentica o usuário e retorna um token JWT.</summary>
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await context.Usuarios.SingleOrDefaultAsync(u => u.Email == email);
        if (usuario is null || !BCrypt.Net.BCrypt.Verify(dto.Senha, usuario.SenhaHash))
            return Unauthorized(new { mensagem = "E-mail ou senha inválidos." });

        var expiracaoMinutos = int.TryParse(configuration["Jwt:ExpiresInMinutes"], out var minutos) ? minutos : 60;

        return Ok(new
        {
            token = tokenService.GerarToken(usuario),
            tipo = "Bearer",
            expiracaoMinutos,
            usuario = new { usuario.Id, usuario.Nome, usuario.Email, usuario.Perfil }
        });
    }
}
