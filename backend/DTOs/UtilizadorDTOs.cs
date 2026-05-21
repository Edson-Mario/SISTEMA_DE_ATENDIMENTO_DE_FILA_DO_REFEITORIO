using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class UtilizadorDto
{
    public int IdUtilizador { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string TipoUsuario { get; set; } = string.Empty;
    public string Idioma { get; set; } = "pt";
    public string Tema { get; set; } = "light";
    public DateTime DataCriacao { get; set; }
}

public class UpdateUtilizadorDto
{
    [MaxLength(100)]
    public string? Nome { get; set; }

    [MaxLength(20)]
    public string? Telefone { get; set; }

    [MaxLength(10)]
    public string? Idioma { get; set; }

    [MaxLength(10)]
    public string? Tema { get; set; }
}

public class UpdatePerfilDto
{
    [MaxLength(100)]
    public string? Nome { get; set; }

    [MaxLength(20)]
    public string? Telefone { get; set; }

    [MaxLength(10)]
    public string? Idioma { get; set; }

    [MaxLength(10)]
    public string? Tema { get; set; }
}
