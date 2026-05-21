using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Relatorio
{
    [Key]
    public int IdRelatorio { get; set; }

    [Required, MaxLength(50)]
    public string Tipo { get; set; } = string.Empty;

    public DateTime DataGeracao { get; set; } = DateTime.UtcNow;

    [Required, MaxLength(10)]
    public string Formato { get; set; } = "PDF";

    public int IdAdmin { get; set; }

    // Navigation properties
    [ForeignKey(nameof(IdAdmin))]
    public Utilizador Admin { get; set; } = null!;
}
