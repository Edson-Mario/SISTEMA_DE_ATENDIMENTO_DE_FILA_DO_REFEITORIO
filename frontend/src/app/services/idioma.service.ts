import { Injectable, signal } from '@angular/core';

export type Idioma = 'pt' | 'en';

const translations: Record<Idioma, Record<string, string>> = {
  pt: {
    'bem-vindo': 'Bem-vindo',
    'login': 'Entrar',
    'register': 'Registar',
    'logout': 'Sair',
    'email': 'Email',
    'senha': 'Senha',
    'nome': 'Nome',
    'confirmar': 'Confirmar',
    'cancelar': 'Cancelar',
    'guardar': 'Guardar',
    'editar': 'Editar',
    'eliminar': 'Eliminar',
    'pesquisar': 'Pesquisar',
    'carregar': 'Carregar',
    'sem-dados': 'Sem dados disponíveis',
    'erro': 'Ocorreu um erro',
    'sucesso': 'Operação realizada com sucesso',
    'fila': 'Fila',
    'senha-atual': 'Senha Atual',
    'selecionar-senha': 'Selecionar Senha',
    'estado-fila': 'Estado da Fila',
    'dashboard': 'Painel',
    'utilizadores': 'Utilizadores',
    'atendentes': 'Atendentes',
    'refeicoes': 'Refeições',
    'relatorios': 'Relatórios',
    'total-atendimentos': 'Total de Atendimentos',
    'tempo-medio': 'Tempo Médio de Espera',
    'senhas-ativas': 'Senhas Ativas',
    'senhas-hoje': 'Senhas Hoje',
    'recuperar-senha': 'Recuperar Senha',
    'tema': 'Tema',
    'idioma': 'Idioma',
    'escuro': 'Escuro',
    'claro': 'Claro',
    'painel-attendant': 'Painel do Atendente',
    'chamar-senha': 'Chamar Senha',
    'confirmar-atendimento': 'Confirmar Atendimento',
    'cancelar-atendimento': 'Cancelar',
    'novo': 'Novo',
    'ativo': 'Ativo',
    'inativo': 'Inativo',
    'pendente': 'Pendente',
    'chamado': 'Chamado',
    'atendido': 'Atendido',
    'exportar-csv': 'Exportar CSV',
    'exportar-pdf': 'Exportar PDF'
  },
  en: {
    'bem-vindo': 'Welcome',
    'login': 'Login',
    'register': 'Register',
    'logout': 'Logout',
    'email': 'Email',
    'senha': 'Password',
    'nome': 'Name',
    'confirmar': 'Confirm',
    'cancelar': 'Cancel',
    'guardar': 'Save',
    'editar': 'Edit',
    'eliminar': 'Delete',
    'pesquisar': 'Search',
    'carregar': 'Load',
    'sem-dados': 'No data available',
    'erro': 'An error occurred',
    'sucesso': 'Operation completed successfully',
    'fila': 'Queue',
    'senha-atual': 'Current Ticket',
    'selecionar-senha': 'Select Ticket',
    'estado-fila': 'Queue Status',
    'dashboard': 'Dashboard',
    'utilizadores': 'Users',
    'atendentes': 'Attendants',
    'refeicoes': 'Meals',
    'relatorios': 'Reports',
    'total-atendimentos': 'Total Attendances',
    'tempo-medio': 'Average Wait Time',
    'senhas-ativas': 'Active Tickets',
    'senhas-hoje': 'Tickets Today',
    'recuperar-senha': 'Recover Password',
    'tema': 'Theme',
    'idioma': 'Language',
    'escuro': 'Dark',
    'claro': 'Light',
    'painel-attendant': 'Attendant Panel',
    'chamar-senha': 'Call Ticket',
    'confirmar-atendimento': 'Confirm Attendance',
    'cancelar-atendimento': 'Cancel',
    'novo': 'New',
    'ativo': 'Active',
    'inativo': 'Inactive',
    'pendente': 'Pending',
    'chamado': 'Called',
    'atendido': 'Attended',
    'exportar-csv': 'Export CSV',
    'exportar-pdf': 'Export PDF'
  }
};

@Injectable({ providedIn: 'root' })
export class IdiomaService {
  private readonly idioma = signal<Idioma>(this.loadIdioma());

  readonly currentIdioma = this.idioma.asReadonly();

  private loadIdioma(): Idioma {
    const stored = localStorage.getItem('idioma');
    if (stored === 'pt' || stored === 'en') {
      return stored;
    }
    return 'pt';
  }

  setIdioma(idioma: Idioma): void {
    localStorage.setItem('idioma', idioma);
    this.idioma.set(idioma);
  }

  translate(key: string): string {
    const current = this.idioma();
    return translations[current][key] ?? key;
  }

  t(key: string): string {
    return this.translate(key);
  }
}
