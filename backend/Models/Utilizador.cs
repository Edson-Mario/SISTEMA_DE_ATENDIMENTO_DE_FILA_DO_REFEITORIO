using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Utilizador
{
    [Key]
    public int IdUtilizador { get; set; }

    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string Senha { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefone { get; set; }

    [Required, MaxLength(20)]
    public string TipoUsuario { get; set; } = "Cliente";

    [MaxLength(10)]
    public string Idioma { get; set; } = "pt";

    [MaxLength(10)]
    public string Tema { get; set; } = "light";

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<Fila> FilasComoCliente { get; set; } = new List<Fila>();
    public Atendente? Atendente { get; set; }
    public ICollection<Relatorio> RelatoriosComoAdmin { get; set; } = new List<Relatorio>();
}
