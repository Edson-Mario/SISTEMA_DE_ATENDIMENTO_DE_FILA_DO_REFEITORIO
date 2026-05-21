using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Refeicao
{
    [Key]
    public int IdRefeicao { get; set; }

    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descricao { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal Preco { get; set; }

    public int Quantidade { get; set; }

    public bool Disponibilidade { get; set; } = true;

    // Navigation properties
    public ICollection<Fila> Filas { get; set; } = new List<Fila>();
}
