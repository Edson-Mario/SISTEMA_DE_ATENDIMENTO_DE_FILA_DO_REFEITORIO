using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Atendente
{
    [Key]
    public int IdAtendente { get; set; }

    public int IdUtilizador { get; set; }

    [MaxLength(50)]
    public string? Turno { get; set; }

    [Required, MaxLength(20)]
    public string Estado { get; set; } = "ativo";

    // Navigation properties
    [ForeignKey(nameof(IdUtilizador))]
    public Utilizador Utilizador { get; set; } = null!;

    public ICollection<Fila> Filas { get; set; } = new List<Fila>();
}
