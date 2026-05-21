import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap, map } from 'rxjs';
import { environment } from '../../environments/environment';

export interface User {
  idUtilizador: number;
  nome: string;
  email: string;
  telefone?: string;
  tipoUsuario: string;
  idioma: string;
  tema: string;
  dataCriacao: string;
}

export interface LoginResponse {
  token: string;
  expiracao: string;
  utilizador: User;
}

export interface RegisterData {
  nome: string;
  email: string;
  senha: string;
  telefone?: string;
  tipoUsuario?: string;
}

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  private readonly currentUser = signal<User | null>(this.loadUser());
  private readonly token = signal<string | null>(localStorage.getItem('token'));

  readonly user = this.currentUser.asReadonly();
  readonly isLoggedIn = computed(() => !!this.token());

  private loadUser(): User | null {
    const stored = localStorage.getItem('user');
    if (stored) {
      try {
        return JSON.parse(stored) as User;
      } catch {
        return null;
      }
    }
    return null;
  }

  login(email: string, senha: string): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/auth/login`, { email, senha }).pipe(
      tap((response) => {
        localStorage.setItem('token', response.token);
        localStorage.setItem('user', JSON.stringify(response.utilizador));
        this.token.set(response.token);
        this.currentUser.set(response.utilizador);
      })
    );
  }

  register(data: RegisterData): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.apiUrl}/auth/register`, data).pipe(
      tap((response) => {
        localStorage.setItem('token', response.token);
        localStorage.setItem('user', JSON.stringify(response.utilizador));
        this.token.set(response.token);
        this.currentUser.set(response.utilizador);
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    this.token.set(null);
    this.currentUser.set(null);
  }

  getPerfil(id: number): Observable<User> {
    return this.http.get<User>(`${this.apiUrl}/auth/perfil/${id}`);
  }

  updatePerfil(id: number, data: Partial<User>): Observable<User> {
    return this.http.put<User>(`${this.apiUrl}/auth/perfil/${id}`, data).pipe(
      tap((updatedUser) => {
        localStorage.setItem('user', JSON.stringify(updatedUser));
        this.currentUser.set(updatedUser);
      })
    );
  }

  recuperarSenha(email: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/auth/recuperar-senha`, { email });
  }

  redefinirSenha(email: string, novaSenha: string): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/auth/redefinir-senha`, { email, novaSenha });
  }

  getToken(): string | null {
    return this.token();
  }

  getCurrentUser(): User | null {
    return this.currentUser();
  }
}
