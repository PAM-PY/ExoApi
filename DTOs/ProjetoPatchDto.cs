using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs;

public class ProjetoPatchDto
{
    [StringLength(150, MinimumLength = 2)]
    public string? Nome { get; set; }

    [StringLength(1000)]
    public string? Descricao { get; set; }

    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }

    [StringLength(30)]
    public string? Status { get; set; }
}
