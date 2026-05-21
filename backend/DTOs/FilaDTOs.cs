using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class FilaDto
{
    public int IdFila { get; set; }
    public string Senha { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime DataEntrada { get; set; }
    public DateTime? HoraChamada { get; set; }
    public DateTime? HoraAtendimento { get; set; }
    public int IdCliente { get; set; }
    public string NomeCliente { get; set; } = string.Empty;
    public int IdRefeicao { get; set; }
    public string NomeRefeicao { get; set; } = string.Empty;
    public string? DescricaoRefeicao { get; set; }
    public decimal PrecoRefeicao { get; set; }
    public int QuantidadeRefeicao { get; set; }
    public int? IdAtendente { get; set; }
    public string? NomeAtendente { get; set; }
}

public class CreateFilaDto
{
    [Required]
    public int IdRefeicao { get; set; }

    [MaxLength(500)]
    public string? DescricaoPedido { get; set; }
}

public class UpdateStatusFilaDto
{
    [Required, MaxLength(30)]
    public string Status { get; set; } = string.Empty;

    public int? IdAtendente { get; set; }
}

public class ChamarSenhaDto
{
    public int IdUtilizador { get; set; }
}
