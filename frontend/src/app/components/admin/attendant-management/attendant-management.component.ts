import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AtendenteService, Atendente } from '../../../services/atendente.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-attendant-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './attendant-management.component.html',
  styleUrl: './attendant-management.component.scss'
})
export class AttendantManagementComponent implements OnInit {
  private readonly atendenteService = inject(AtendenteService);
  private readonly idiomaService = inject(IdiomaService);

  atendentes = signal<Atendente[]>([]);
  loading = signal(true);
  showAddForm = signal(false);
  editingId = signal<number | null>(null);
  deleteConfirmId = signal<number | null>(null);
  error = signal('');
  success = signal('');

  // New attendant form fields
  newNome = '';
  newEmail = '';
  newSenha = '';
  newTelefone = '';
  newTurno = '';

  editTurno = '';
  editEstado = '';

  ngOnInit(): void {
    this.loadAtendentes();
  }

  private loadAtendentes(): void {
    this.atendenteService.getAll().subscribe({
      next: (data) => {
        this.atendentes.set(data);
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

  toggleAddForm(): void {
    this.showAddForm.set(!this.showAddForm());
    if (!this.showAddForm()) {
      this.resetForm();
    }
    this.error.set('');
    this.success.set('');
  }

  private resetForm(): void {
    this.newNome = '';
    this.newEmail = '';
    this.newSenha = '';
    this.newTelefone = '';
    this.newTurno = '';
  }

  addAtendente(): void {
    this.error.set('');
    this.success.set('');

    if (!this.newNome || !this.newEmail || !this.newSenha) {
      this.error.set(this.idioma() === 'pt'
        ? 'Preencha todos os campos obrigatorios'
        : 'Fill in all required fields');
      return;
    }

    if (this.newSenha.length < 6) {
      this.error.set(this.idioma() === 'pt'
        ? 'A senha deve ter pelo menos 6 caracteres'
        : 'Password must have at least 6 characters');
      return;
    }

    this.atendenteService.createWithUser({
      nome: this.newNome,
      email: this.newEmail,
      senha: this.newSenha,
      telefone: this.newTelefone || undefined,
      turno: this.newTurno || undefined
    }).subscribe({
      next: () => {
        this.showAddForm.set(false);
        this.resetForm();
        this.success.set(this.idioma() === 'pt'
          ? 'Atendente criado com sucesso'
          : 'Attendant created successfully');
        this.loadAtendentes();
      },
      error: (err) => {
        this.error.set(err.error?.message || (this.idioma() === 'pt'
          ? 'Erro ao criar atendente'
          : 'Error creating attendant'));
      }
    });
  }

  startEdit(atendente: Atendente): void {
    this.editingId.set(atendente.idAtendente);
    this.editTurno = atendente.turno || '';
    this.editEstado = atendente.estado;
  }

  cancelEdit(): void {
    this.editingId.set(null);
  }

  saveEdit(id: number): void {
    this.atendenteService.update(id, {
      turno: this.editTurno,
      estado: this.editEstado
    }).subscribe({
      next: () => {
        this.editingId.set(null);
        this.loadAtendentes();
      },
      error: () => {}
    });
  }

  toggleEstado(atendente: Atendente): void {
    this.atendenteService.update(atendente.idAtendente, {
      estado: atendente.estado === 'ativo' ? 'inativo' : 'ativo'
    }).subscribe({
      next: () => this.loadAtendentes(),
      error: () => {}
    });
  }

  confirmDelete(id: number): void {
    this.deleteConfirmId.set(id);
  }

  cancelDelete(): void {
    this.deleteConfirmId.set(null);
  }

  deleteAtendente(id: number): void {
    this.atendenteService.delete(id).subscribe({
      next: () => {
        this.deleteConfirmId.set(null);
        this.loadAtendentes();
      },
      error: () => {}
    });
  }
}
