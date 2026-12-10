using System.ComponentModel.DataAnnotations;

namespace ExoApi.Models;

public class Usuario
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(255)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(255)]
    public string SenhaHash { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Perfil { get; set; } = "User";

    public ICollection<Projeto> Projetos { get; set; } = new List<Projeto>();
}
