using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Fila
{
    [Key]
    public int IdFila { get; set; }

    [Required, MaxLength(20)]
    public string Senha { get; set; } = string.Empty;

    [Required, MaxLength(30)]
    public string Status { get; set; } = "aguardando";

    public DateTime DataEntrada { get; set; } = DateTime.UtcNow;

    public DateTime? HoraChamada { get; set; }

    public DateTime? HoraAtendimento { get; set; }

    // Foreign Keys
    public int IdCliente { get; set; }

    public int IdRefeicao { get; set; }

    public int? IdAtendente { get; set; }

    // Navigation properties
    [ForeignKey(nameof(IdCliente))]
    public Utilizador Cliente { get; set; } = null!;

    [ForeignKey(nameof(IdRefeicao))]
    public Refeicao Refeicao { get; set; } = null!;

    [ForeignKey(nameof(IdAtendente))]
    public Atendente? Atendente { get; set; }
}
