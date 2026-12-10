using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

public class ProjetoAtualizarDto
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }

    [Required, StringLength(30)]
    public string Status { get; set; } = "Planejado";
}
