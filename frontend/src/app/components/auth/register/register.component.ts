import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './register.component.html',
  styleUrl: './register.component.scss'
})
export class RegisterComponent {
  private readonly authService = inject(AuthService);
  private readonly idiomaService = inject(IdiomaService);
  private readonly router = inject(Router);

  nome = '';
  email = '';
  senha = '';
  confirmarSenha = '';
  telefone = '';
  tipo = 'Cliente';
  loading = signal(false);
  error = signal('');

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  onSubmit(): void {
    if (!this.nome || !this.email || !this.senha || !this.confirmarSenha) {
      this.error.set(this.idioma() === 'pt'
        ? 'Preencha todos os campos obrigatorios'
        : 'Fill in all required fields');
      return;
    }

    if (this.senha !== this.confirmarSenha) {
      this.error.set(this.idioma() === 'pt'
        ? 'As senhas nao coincidem'
        : 'Passwords do not match');
      return;
    }

    if (this.senha.length < 6) {
      this.error.set(this.idioma() === 'pt'
        ? 'A senha deve ter pelo menos 6 caracteres'
        : 'Password must be at least 6 characters');
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.authService.register({
      nome: this.nome,
      email: this.email,
      senha: this.senha,
      tipoUsuario: this.tipo
    }).subscribe({
      next: () => {
        this.loading.set(false);
        this.router.navigate(['/']);
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.message || (this.idioma() === 'pt'
          ? 'Erro ao registrar. Tente novamente.'
          : 'Registration failed. Please try again.'));
      }
    });
  }
}
