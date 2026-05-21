using System.ComponentModel.DataAnnotations;

namespace backend.DTOs;

public class AtendenteDto
{
    public int IdAtendente { get; set; }
    public int IdUtilizador { get; set; }
    public string NomeUtilizador { get; set; } = string.Empty;
    public string EmailUtilizador { get; set; } = string.Empty;
    public string? Turno { get; set; }
    public string Estado { get; set; } = string.Empty;
}

public class CreateAtendenteDto
{
    [Required]
    public int IdUtilizador { get; set; }

    [MaxLength(50)]
    public string? Turno { get; set; }
}

public class CreateAtendenteComUtilizadorDto
{
    [Required, MaxLength(100)]
    public string Nome { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(6)]
    public string Senha { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? Telefone { get; set; }

    [MaxLength(50)]
    public string? Turno { get; set; }
}

public class UpdateAtendenteDto
{
    [MaxLength(50)]
    public string? Turno { get; set; }

    [MaxLength(20)]
    public string? Estado { get; set; }
}
