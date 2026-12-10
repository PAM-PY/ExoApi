using ExoApi.DTOs;

namespace ExoApi.Services;

public interface IProjetoService
{
    Task<IReadOnlyList<ProjetoRespostaDto>> ListarAsync(int usuarioId, bool administrador);
    Task<ProjetoRespostaDto?> ObterPorIdAsync(int id, int usuarioId, bool administrador);
    Task<ProjetoRespostaDto> CriarAsync(ProjetoCriarDto dto, int usuarioId);
    Task<ProjetoRespostaDto?> AtualizarAsync(int id, ProjetoAtualizarDto dto, int usuarioId, bool administrador);
    Task<ProjetoRespostaDto?> AtualizarParcialAsync(int id, ProjetoPatchDto dto, int usuarioId, bool administrador);
    Task<bool> ExcluirAsync(int id);
}
