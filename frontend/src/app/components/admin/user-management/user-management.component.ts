import { Component, inject, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { UtilizadorService, Utilizador } from '../../../services/utilizador.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-user-management',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-management.component.html',
  styleUrl: './user-management.component.scss'
})
export class UserManagementComponent implements OnInit {
  private readonly utilizadorService = inject(UtilizadorService);
  private readonly idiomaService = inject(IdiomaService);

  users = signal<Utilizador[]>([]);
  filteredUsers = signal<Utilizador[]>([]);
  loading = signal(true);
  searchQuery = signal('');
  filterTipo = signal('');
  editingUser = signal<Utilizador | null>(null);
  editNome = '';
  editEmail = '';
  editTipo = '';
  deleteConfirmId = signal<number | null>(null);

  ngOnInit(): void {
    this.loadUsers();
  }

  private loadUsers(): void {
    this.utilizadorService.getAll().subscribe({
      next: (data) => {
        this.users.set(data);
        this.applyFilters();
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

  onSearch(query: string): void {
    this.searchQuery.set(query);
    this.applyFilters();
  }

  onFilterTipo(tipo: string): void {
    this.filterTipo.set(tipo);
    this.applyFilters();
  }

  private applyFilters(): void {
    let result = this.users();
    const q = this.searchQuery().toLowerCase();
    const tipo = this.filterTipo();

    if (q) {
      result = result.filter(u =>
        u.nome.toLowerCase().includes(q) ||
        u.email.toLowerCase().includes(q)
      );
    }

    if (tipo) {
      result = result.filter(u => u.tipoUsuario === tipo);
    }

    this.filteredUsers.set(result);
  }

  startEdit(user: Utilizador): void {
    this.editingUser.set(user);
    this.editNome = user.nome;
    this.editEmail = user.email;
    this.editTipo = user.tipoUsuario;
  }

  cancelEdit(): void {
    this.editingUser.set(null);
  }

  saveEdit(): void {
    const user = this.editingUser();
    if (!user) return;

    this.utilizadorService.update(user.idUtilizador, {
      nome: this.editNome,
      tipoUsuario: this.editTipo
    }).subscribe({
      next: () => {
        this.editingUser.set(null);
        this.loadUsers();
      },
      error: () => {}
    });
  }

  confirmDelete(id: number): void {
    this.deleteConfirmId.set(id);
  }

  cancelDelete(): void {
    this.deleteConfirmId.set(null);
  }

  deleteUser(id: number): void {
    this.utilizadorService.delete(id).subscribe({
      next: () => {
        this.deleteConfirmId.set(null);
        this.loadUsers();
      },
      error: () => {}
    });
  }

  formatDate(dateStr: string): string {
    if (!dateStr) return '--';
    const d = new Date(dateStr);
    return d.toLocaleDateString('pt-BR');
  }
}
