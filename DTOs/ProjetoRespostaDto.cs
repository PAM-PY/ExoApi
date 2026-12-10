namespace ExoApi.DTOs;

public record ProjetoRespostaDto(
    int Id,
    string Nome,
    string? Descricao,
    DateTime? DataInicio,
    DateTime? DataFim,
    string Status,
    int UsuarioId
);
