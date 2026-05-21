import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FilaService, Fila } from '../../../services/fila.service';
import { RelatorioService, DashboardData } from '../../../services/relatorio.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.scss'
})
export class AdminDashboardComponent implements OnInit {
  private readonly filaService = inject(FilaService);
  private readonly relatorioService = inject(RelatorioService);
  private readonly idiomaService = inject(IdiomaService);

  dashboard = signal<DashboardData | null>(null);
  recentTickets = signal<Fila[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.relatorioService.getDashboard().subscribe({
      next: (data) => {
        this.dashboard.set(data);
        this.loading.set(false);
      },
      error: () => this.loading.set(false)
    });

    this.filaService.getAll().subscribe({
      next: (data) => this.recentTickets.set(data.slice(0, 10)),
      error: () => {}
    });
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  getStatusLabel(status: string): string {
    switch (status.toLowerCase()) {
      case 'aguardando': return this.idioma() === 'pt' ? 'Aguardando' : 'Waiting';
      case 'chamada': return this.idioma() === 'pt' ? 'Chamada' : 'Called';
      case 'atendida': return this.idioma() === 'pt' ? 'Atendida' : 'Attended';
      case 'cancelada': return this.idioma() === 'pt' ? 'Cancelada' : 'Cancelled';
      default: return status;
    }
  }

  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'aguardando': return 'status--waiting';
      case 'chamada': return 'status--called';
      case 'atendida': return 'status--attended';
      case 'cancelada': return 'status--cancelled';
      default: return '';
    }
  }

  formatTime(dateStr: string): string {
    if (!dateStr) return '--:--';
    const d = new Date(dateStr);
    return d.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
  }
}
