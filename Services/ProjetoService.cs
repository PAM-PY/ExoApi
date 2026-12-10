using ExoApi.Data;
using ExoApi.DTOs;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Services;

public class ProjetoService(AppDbContext context) : IProjetoService
{
    private static ProjetoRespostaDto ParaDto(Projeto p) =>
        new(p.Id, p.Nome, p.Descricao, p.DataInicio, p.DataFim, p.Status, p.UsuarioId);

    public async Task<IReadOnlyList<ProjetoRespostaDto>> ListarAsync(int usuarioId, bool administrador)
    {
        var query = context.Projetos.AsNoTracking();
        if (!administrador) query = query.Where(p => p.UsuarioId == usuarioId);
        return await query.OrderBy(p => p.Id).Select(p => new ProjetoRespostaDto(
            p.Id, p.Nome, p.Descricao, p.DataInicio, p.DataFim, p.Status, p.UsuarioId)).ToListAsync();
    }

    public async Task<ProjetoRespostaDto?> ObterPorIdAsync(int id, int usuarioId, bool administrador)
    {
        var p = await context.Projetos.AsNoTracking().FirstOrDefaultAsync(p =>
            p.Id == id && (administrador || p.UsuarioId == usuarioId));
        return p is null ? null : ParaDto(p);
    }

    public async Task<ProjetoRespostaDto> CriarAsync(ProjetoCriarDto dto, int usuarioId)
    {
        ValidarDatas(dto.DataInicio, dto.DataFim);
        var projeto = new Projeto
        {
            Nome = dto.Nome.Trim(),
            Descricao = dto.Descricao,
            DataInicio = dto.DataInicio,
            DataFim = dto.DataFim,
            Status = string.IsNullOrWhiteSpace(dto.Status) ? "Planejado" : dto.Status.Trim(),
            UsuarioId = usuarioId
        };
        context.Projetos.Add(projeto);
        await context.SaveChangesAsync();
        return ParaDto(projeto);
    }

    public async Task<ProjetoRespostaDto?> AtualizarAsync(int id, ProjetoAtualizarDto dto, int usuarioId, bool administrador)
    {
        var projeto = await BuscarEditavel(id, usuarioId, administrador);
        if (projeto is null) return null;
        ValidarDatas(dto.DataInicio, dto.DataFim);
        projeto.Nome = dto.Nome.Trim();
        projeto.Descricao = dto.Descricao;
        projeto.DataInicio = dto.DataInicio;
        projeto.DataFim = dto.DataFim;
        projeto.Status = dto.Status.Trim();
        await context.SaveChangesAsync();
        return ParaDto(projeto);
    }

    public async Task<ProjetoRespostaDto?> AtualizarParcialAsync(int id, ProjetoPatchDto dto, int usuarioId, bool administrador)
    {
        var projeto = await BuscarEditavel(id, usuarioId, administrador);
        if (projeto is null) return null;
        var inicio = dto.DataInicio ?? projeto.DataInicio;
        var fim = dto.DataFim ?? projeto.DataFim;
        ValidarDatas(inicio, fim);
        if (dto.Nome is not null) projeto.Nome = dto.Nome.Trim();
        if (dto.Descricao is not null) projeto.Descricao = dto.Descricao;
        if (dto.DataInicio.HasValue) projeto.DataInicio = dto.DataInicio;
        if (dto.DataFim.HasValue) projeto.DataFim = dto.DataFim;
        if (dto.Status is not null) projeto.Status = dto.Status.Trim();
        await context.SaveChangesAsync();
        return ParaDto(projeto);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var projeto = await context.Projetos.FindAsync(id);
        if (projeto is null) return false;
        context.Projetos.Remove(projeto);
        await context.SaveChangesAsync();
        return true;
    }

    private Task<Projeto?> BuscarEditavel(int id, int usuarioId, bool administrador) =>
        context.Projetos.FirstOrDefaultAsync(p => p.Id == id && (administrador || p.UsuarioId == usuarioId));

    private static void ValidarDatas(DateTime? inicio, DateTime? fim)
    {
        if (inicio.HasValue && fim.HasValue && fim.Value.Date < inicio.Value.Date)
            throw new ArgumentException("A data final não pode ser anterior à data inicial.");
    }
}
