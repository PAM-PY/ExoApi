using System.Security.Claims;
using ExoApi.DTOs;
using ExoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ExoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjetosController(IProjetoService service) : ControllerBase
{
    private int UsuarioId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool EhAdmin => User.IsInRole("Admin");

    /// <summary>Lista os projetos do usuário autenticado (administradores visualizam todos).</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ProjetoRespostaDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar() =>
        Ok(await service.ListarAsync(UsuarioId, EhAdmin));

    /// <summary>Consulta um projeto por identificador.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProjetoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Obter(int id)
    {
        var projeto = await service.ObterPorIdAsync(id, UsuarioId, EhAdmin);
        return projeto is null ? NotFound(new { mensagem = "Projeto não encontrado." }) : Ok(projeto);
    }

    /// <summary>Cadastra um projeto vinculado ao usuário autenticado.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProjetoRespostaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar(ProjetoCriarDto dto)
    {
        var projeto = await service.CriarAsync(dto, UsuarioId);
        return CreatedAtAction(nameof(Obter), new { id = projeto.Id }, projeto);
    }

    /// <summary>Atualiza todos os campos de um projeto.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ProjetoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(int id, ProjetoAtualizarDto dto)
    {
        var projeto = await service.AtualizarAsync(id, dto, UsuarioId, EhAdmin);
        return projeto is null ? NotFound(new { mensagem = "Projeto não encontrado." }) : Ok(projeto);
    }

    /// <summary>Atualiza parcialmente os campos enviados.</summary>
    [HttpPatch("{id:int}")]
    [ProducesResponseType(typeof(ProjetoRespostaDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AtualizarParcial(int id, ProjetoPatchDto dto)
    {
        var projeto = await service.AtualizarParcialAsync(id, dto, UsuarioId, EhAdmin);
        return projeto is null ? NotFound(new { mensagem = "Projeto não encontrado." }) : Ok(projeto);
    }

    /// <summary>Exclui um projeto. Operação restrita ao perfil Admin.</summary>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int id)
    {
        var excluido = await service.ExcluirAsync(id);
        return excluido ? NoContent() : NotFound(new { mensagem = "Projeto não encontrado." });
    }
}
