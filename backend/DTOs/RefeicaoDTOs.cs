using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class RefeicaoDto
{
    public int IdRefeicao { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }
    public bool Disponibilidade { get; set; }
}

public class CreateRefeicaoDto
{
    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Descricao { get; set; }

    public decimal Preco { get; set; }

    public int Quantidade { get; set; }

    public bool Disponibilidade { get; set; } = true;
}

public class UpdateRefeicaoDto
{
    [MaxLength(100)]
    public string? Nome { get; set; }

    [MaxLength(500)]
    public string? Descricao { get; set; }

    public decimal? Preco { get; set; }

    public int? Quantidade { get; set; }

    public bool? Disponibilidade { get; set; }
}
