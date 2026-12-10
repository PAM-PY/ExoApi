using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

public class Projeto
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Nome { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Descricao { get; set; }

    public DateTime? DataInicio { get; set; }
    public DateTime? DataFim { get; set; }

    [Required, StringLength(30)]
    public string Status { get; set; } = "Planejado";

    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
}
