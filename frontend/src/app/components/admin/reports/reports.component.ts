import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RelatorioService, Relatorio } from '../../../services/relatorio.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-reports',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './reports.component.html',
  styleUrl: './reports.component.scss'
})
export class ReportsComponent implements OnInit {
  private readonly relatorioService = inject(RelatorioService);
  private readonly idiomaService = inject(IdiomaService);

  relatorios = signal<Relatorio[]>([]);
  loading = signal(true);
  exporting = signal(false);
  dataInicio = '';
  dataFim = '';

  ngOnInit(): void {
    this.loadRelatorios();
  }

  private loadRelatorios(): void {
    this.relatorioService.getAll().subscribe({
      next: (data) => {
        this.relatorios.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  exportCsv(): void {
    this.exporting.set(true);
    this.relatorioService.exportCsv().subscribe({
      next: (blob) => {
        this.downloadBlob(blob, 'relatorio.csv');
        this.exporting.set(false);
      },
      error: () => this.exporting.set(false)
    });
  }

  exportPdf(): void {
    this.exporting.set(true);
    this.relatorioService.exportPdf().subscribe({
      next: (blob) => {
        this.downloadBlob(blob, 'relatorio.pdf');
        this.exporting.set(false);
      },
      error: () => this.exporting.set(false)
    });
  }

  private downloadBlob(blob: Blob, filename: string): void {
    const url = window.URL.createObjectURL(blob);
    const a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.click();
    window.URL.revokeObjectURL(url);
  }

  formatDate(dateStr: string): string {
    if (!dateStr) return '--';
    return new Date(dateStr).toLocaleDateString('pt-BR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}
