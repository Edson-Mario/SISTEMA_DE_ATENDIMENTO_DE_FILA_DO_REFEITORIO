import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { AuthService } from '../../../services/auth.service';
import { IdiomaService } from '../../../services/idioma.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterModule],
  templateUrl: './login.component.html',
  styleUrl: './login.component.scss'
})
export class LoginComponent {
  private readonly authService = inject(AuthService);
  readonly idiomaService = inject(IdiomaService);
  private readonly router = inject(Router);

  email = '';
  senha = '';
  loading = signal(false);
  error = signal('');

  idioma(): string {
    return this.idiomaService.currentIdioma();
  }

  t(key: string): string {
    return this.idiomaService.t(key);
  }

  onSubmit(): void {
    if (!this.email || !this.senha) {
      this.error.set(this.idioma() === 'pt'
        ? 'Preencha todos os campos'
        : 'Fill in all fields');
      return;
    }

    this.loading.set(true);
    this.error.set('');

    this.authService.login(this.email, this.senha).subscribe({
      next: (response) => {
        this.loading.set(false);
        const tipo = response.utilizador.tipoUsuario;
        if (tipo === 'Administrador') {
          this.router.navigate(['/admin']);
        } else if (tipo === 'Atendente') {
          this.router.navigate(['/atendente']);
        } else {
          this.router.navigate(['/']);
        }
      },
      error: (err) => {
        this.loading.set(false);
        this.error.set(err.error?.message || (this.idioma() === 'pt'
          ? 'Email ou senha incorretos'
          : 'Invalid email or password'));
      }
    });
  }
}
