using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using backend.DTOs;
using backend.Interfaces;
using backend.Models;
using CsvHelper;
using CsvHelper.Configuration;
using iTextSharp.text;
using iTextSharp.text.pdf;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class RelatoriosController : ControllerBase
{
    private readonly IRelatorioRepository _relatorioRepo;
    private readonly IFilaRepository _filaRepo;
    private readonly IUtilizadorRepository _utilizadorRepo;
    private readonly IRefeicaoRepository _refeicaoRepo;

    public RelatoriosController(
        IRelatorioRepository relatorioRepo,
        IFilaRepository filaRepo,
        IUtilizadorRepository utilizadorRepo,
        IRefeicaoRepository refeicaoRepo)
    {
        _relatorioRepo = relatorioRepo;
        _filaRepo = filaRepo;
        _utilizadorRepo = utilizadorRepo;
        _refeicaoRepo = refeicaoRepo;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<RelatorioDto>>> GetAll()
    {
        var items = await _relatorioRepo.GetAllAsync();
        return Ok(items.Select(MapToDto));
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RelatorioDto>> GetById(int id)
    {
        var item = await _relatorioRepo.GetByIdAsync(id);
        if (item == null) return NotFound();
        return Ok(MapToDto(item));
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardDto>> GetDashboard()
    {
        var todasFilas = await _filaRepo.GetAllAsync();
        var hoje = DateTime.UtcNow.Date;
        var filasHoje = todasFilas.Where(f => f.DataEntrada.Date == hoje).ToList();

        var clientes = await _utilizadorRepo.GetByTipoAsync("Cliente");
        var atendentes = await _utilizadorRepo.GetByTipoAsync("Atendente");
        var refeicoes = await _refeicaoRepo.GetAllAsync();

        return Ok(new DashboardDto
        {
            TotalSenhasHoje = filasHoje.Count,
            SenhasAguardando = filasHoje.Count(f => f.Status == "aguardando"),
            SenhasChamadas = filasHoje.Count(f => f.Status == "chamada"),
            SenhasAtendidas = filasHoje.Count(f => f.Status == "atendida"),
            TotalClientes = clientes.Count(),
            TotalAtendentes = atendentes.Count(),
            TotalRefeicoes = refeicoes.Count(),
            UltimasSenhas = filasHoje.Take(10).Select(f => new FilaDto
            {
                IdFila = f.IdFila,
                Senha = f.Senha,
                Status = f.Status,
                DataEntrada = f.DataEntrada,
                NomeCliente = f.Cliente?.Nome ?? "",
                NomeRefeicao = f.Refeicao?.Nome ?? ""
            }).ToList()
        });
    }

    [HttpGet("export/csv")]
    public async Task<IActionResult> ExportCsv()
    {
        var filas = await _filaRepo.GetAllAsync();
        var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        using var memoryStream = new MemoryStream();
        using var writer = new StreamWriter(memoryStream);
        using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));

        csv.WriteField("Senha");
        csv.WriteField("Cliente");
        csv.WriteField("Refeicao");
        csv.WriteField("Status");
        csv.WriteField("Data Entrada");
        csv.WriteField("Hora Chamada");
        csv.WriteField("Hora Atendimento");
        csv.WriteField("Atendente");
        csv.NextRecord();

        foreach (var fila in filas)
        {
            csv.WriteField(fila.Senha);
            csv.WriteField(fila.Cliente?.Nome ?? "");
            csv.WriteField(fila.Refeicao?.Nome ?? "");
            csv.WriteField(fila.Status);
            csv.WriteField(fila.DataEntrada.ToString("dd/MM/yyyy HH:mm"));
            csv.WriteField(fila.HoraChamada?.ToString("dd/MM/yyyy HH:mm") ?? "");
            csv.WriteField(fila.HoraAtendimento?.ToString("dd/MM/yyyy HH:mm") ?? "");
            csv.WriteField(fila.Atendente?.Utilizador?.Nome ?? "");
            csv.NextRecord();
        }

        await writer.FlushAsync();
        memoryStream.Position = 0;

        // Save report record
        await _relatorioRepo.CreateAsync(new Relatorio
        {
            Tipo = "Fila",
            Formato = "CSV",
            IdAdmin = adminId
        });

        return File(memoryStream.ToArray(), "text/csv", $"relatorio_fila_{DateTime.UtcNow:yyyyMMdd}.csv");
    }

    [HttpGet("export/pdf")]
    public async Task<IActionResult> ExportPdf()
    {
        var filas = await _filaRepo.GetAllAsync();
        var adminId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        using var memoryStream = new MemoryStream();
        var document = new Document(PageSize.A4, 25, 25, 30, 30);
        var writer = PdfWriter.GetInstance(document, memoryStream);

        document.Open();

        // Title
        var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18, new BaseColor(64, 64, 64));
        var title = new Paragraph("Relatorio de Fila - Refeitorio", titleFont)
        {
            Alignment = Element.ALIGN_CENTER,
            SpacingAfter = 20
        };
        document.Add(title);

        // Date
        var dateFont = FontFactory.GetFont(FontFactory.HELVETICA, 10, new BaseColor(128, 128, 128));
        var dateParagraph = new Paragraph($"Gerado em: {DateTime.UtcNow:dd/MM/yyyy HH:mm}", dateFont)
        {
            Alignment = Element.ALIGN_RIGHT,
            SpacingAfter = 20
        };
        document.Add(dateParagraph);

        // Table
        var table = new PdfPTable(7) { WidthPercentage = 100 };
        table.SetWidths(new float[] { 10, 15, 20, 10, 15, 15, 15 });

        var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 9, new BaseColor(255, 255, 255));
        var headerBg = new BaseColor(52, 73, 94);

        string[] headers = { "Senha", "Cliente", "Refeicao", "Status", "Entrada", "Chamada", "Atendimento" };
        foreach (var header in headers)
        {
            table.AddCell(new PdfPCell(new Phrase(header, headerFont))
            {
                BackgroundColor = headerBg,
                HorizontalAlignment = Element.ALIGN_CENTER,
                Padding = 5
            });
        }

        var cellFont = FontFactory.GetFont(FontFactory.HELVETICA, 8, new BaseColor(0, 0, 0));
        foreach (var fila in filas)
        {
            table.AddCell(new PdfPCell(new Phrase(fila.Senha, cellFont)) { Padding = 4 });
            table.AddCell(new PdfPCell(new Phrase(fila.Cliente?.Nome ?? "", cellFont)) { Padding = 4 });
            table.AddCell(new PdfPCell(new Phrase(fila.Refeicao?.Nome ?? "", cellFont)) { Padding = 4 });
            table.AddCell(new PdfPCell(new Phrase(fila.Status, cellFont)) { Padding = 4 });
            table.AddCell(new PdfPCell(new Phrase(fila.DataEntrada.ToString("dd/MM HH:mm"), cellFont)) { Padding = 4 });
            table.AddCell(new PdfPCell(new Phrase(fila.HoraChamada?.ToString("dd/MM HH:mm") ?? "-", cellFont)) { Padding = 4 });
            table.AddCell(new PdfPCell(new Phrase(fila.HoraAtendimento?.ToString("dd/MM HH:mm") ?? "-", cellFont)) { Padding = 4 });
        }

        document.Add(table);
        document.Close();

        // Save report record
        await _relatorioRepo.CreateAsync(new Relatorio
        {
            Tipo = "Fila",
            Formato = "PDF",
            IdAdmin = adminId
        });

        return File(memoryStream.ToArray(), "application/pdf", $"relatorio_fila_{DateTime.UtcNow:yyyyMMdd}.pdf");
    }

    private static RelatorioDto MapToDto(Relatorio r) => new()
    {
        IdRelatorio = r.IdRelatorio,
        Tipo = r.Tipo,
        DataGeracao = r.DataGeracao,
        Formato = r.Formato,
        IdAdmin = r.IdAdmin,
        NomeAdmin = r.Admin?.Nome ?? ""
    };
}
