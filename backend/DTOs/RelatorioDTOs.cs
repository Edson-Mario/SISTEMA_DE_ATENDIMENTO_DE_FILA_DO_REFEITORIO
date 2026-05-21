namespace backend.DTOs;

public class RelatorioDto
{
    public int IdRelatorio { get; set; }
    public string Tipo { get; set; } = string.Empty;
    public DateTime DataGeracao { get; set; }
    public string Formato { get; set; } = string.Empty;
    public int IdAdmin { get; set; }
    public string NomeAdmin { get; set; } = string.Empty;
}

public class CreateRelatorioDto
{
    public string Tipo { get; set; } = string.Empty;
    public string Formato { get; set; } = "PDF";
}

public class DashboardDto
{
    public int TotalSenhasHoje { get; set; }
    public int SenhasAguardando { get; set; }
    public int SenhasChamadas { get; set; }
    public int SenhasAtendidas { get; set; }
    public int TotalClientes { get; set; }
    public int TotalAtendentes { get; set; }
    public int TotalRefeicoes { get; set; }
    public List<FilaDto> UltimasSenhas { get; set; } = new();
}
