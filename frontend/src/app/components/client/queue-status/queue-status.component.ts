import { Component, inject, signal, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { FilaService, Fila } from '../../../services/fila.service';
import { AuthService } from '../../../services/auth.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-queue-status',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './queue-status.component.html',
  styleUrl: './queue-status.component.scss'
})
export class QueueStatusComponent implements OnInit, OnDestroy {
  private readonly filaService = inject(FilaService);
  private readonly authService = inject(AuthService);
  private readonly idiomaService = inject(IdiomaService);
  private readonly router = inject(Router);

  senhas = signal<Fila[]>([]);
  loading = signal(true);
  private intervalId: ReturnType<typeof setInterval> | null = null;

  ngOnInit(): void {
    this.loadData();
    this.intervalId = setInterval(() => this.loadData(), 5000);
  }

  ngOnDestroy(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
    }
  }

  private loadData(): void {
    const userId = this.authService.getCurrentUser()?.idUtilizador ?? 0;
    this.filaService.getByCliente(userId).subscribe({
      next: (data) => {
        this.senhas.set(data);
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

  getStatusClass(status: string): string {
    switch (status.toLowerCase()) {
      case 'aguardando': return 'status--waiting';
      case 'chamada': return 'status--called';
      case 'atendida': return 'status--attended';
      case 'cancelada': return 'status--cancelled';
      default: return '';
    }
  }

  getStatusLabel(status: string): string {
    const labels: Record<string, Record<string, string>> = {
      aguardando: { pt: 'Aguardando', en: 'Waiting' },
      chamada: { pt: 'Chamada', en: 'Called' },
      atendida: { pt: 'Atendida', en: 'Attended' },
      cancelada: { pt: 'Cancelada', en: 'Cancelled' }
    };
    const lang = this.idioma();
    return labels[status.toLowerCase()]?.[lang] || status;
  }

  isCalled(status: string): boolean {
    return status.toLowerCase() === 'chamada';
  }

  formatTime(dateStr: string): string {
    if (!dateStr) return '--:--';
    const d = new Date(dateStr);
    return d.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' });
  }

  novaSenha(): void {
    this.router.navigate(['/cliente/selecionar']);
  }
}
