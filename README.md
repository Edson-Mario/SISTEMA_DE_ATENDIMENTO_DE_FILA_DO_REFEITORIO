# Sistema de Atendimento - Refeitorio

Sistema fullstack para gestao de fila de refeitorio, permitindo que clientes solicitem senhas de atendimento, atendentes geram a fila e administradores controem todo o sistema.

## Funcionalidades

### Cliente
- Selecionar tipo de refeicao (Cafe da Manha / Almoco)
- Visualizar cardapio com comidas e bebidas
- Selecionar itens com quantidades
- Gerar senha de atendimento
- Acompanhar estado da senha em tempo real
- Cancelar senha

### Atendente
- Visualizar senhas pendentes (aguardando)
- Expandir detalhes da refeicao selecionada
- Chamar senha (muda status para "chamada")
- Confirmar atendimento (muda status para "atendida")
- Cancelar senha
- Estatisticas do dia (pendentes, chamadas, atendidas)

### Administrador
- Dashboard com estatisticas gerais
- Gerir utilizadores (CRUD, filtros por tipo)
- Gerir refeicoes (CRUD, toggle disponibilidade)
- Gerir atendentes (criar com novo utilizador, editar turno/estado)
- Gerar relatorios (export CSV e PDF)
- Visualizar senhas recentes

### Funcionalidades Gerais
- Autenticacao JWT com 3 perfis (Cliente, Atendente, Administrador)
- Modo escuro / modo claro
- Idiomas Portugues / Ingles
- Design responsivo (mobile-first)
- Atualizacao automatica (polling) nas paginas de fila

## Tecnologias Utilizadas

### Backend - ASP.NET Core 8.0

| Pacote | Versao | Finalidade |
|--------|--------|------------|
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.20 | Autenticacao JWT |
| Microsoft.AspNetCore.Identity.EntityFrameworkCore | 8.0.20 | Integracao Identity com EF Core |
| Microsoft.AspNetCore.OpenApi | 8.0.20 | Documentacao OpenAPI |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.20 | ORM para SQL Server |
| Microsoft.EntityFrameworkCore.Tools | 8.0.20 | Migrations e scaffolding |
| Swashbuckle.AspNetCore | 6.6.2 | Swagger UI |
| BCrypt.Net-Next | 4.0.3 | Hash de senhas |
| iTextSharp.LGPLv2.Core | 3.4.20 | Geracao de PDF |
| CsvHelper | 33.0.1 | Geracao de CSV |

### Frontend - Angular 21

| Pacote | Versao | Finalidade |
|--------|--------|------------|
| @angular/core | ^21.2.0 | Nucleo do framework |
| @angular/router | ^21.2.0 | Roteamento SPA |
| @angular/forms | ^21.2.0 | Formularios reativos |
| @angular/common | ^21.2.0 | Modulos comuns |
| rxjs | ~7.8.0 | Programacao reativa |
| typescript | ~5.9.2 | Linguagem base |

### Base de Dados
- **SQL Server Express** (localhost\SQLEXPRESS)
- **Entity Framework Core 8.0** como ORM
- Seed data automatico (admin + 18 refeicoes)

## Arquitetura do Backend

```
backend/
├── Controllers/          # Endpoints REST da API
│   ├── AuthController         # Login, Registro, Recuperar Senha
│   ├── UtilizadoresController # CRUD utilizadores (Admin)
│   ├── RefeicoesController    # CRUD refeicoes
│   ├── FilaController         # Gestao da fila
│   ├── AtendentesController   # Gestao de atendentes
│   └── RelatoriosController   # Dashboard e export CSV/PDF
├── Models/               # Entidades da base de dados
│   ├── Utilizador             # id, nome, email, senha, telefone, tipo, idioma, tema
│   ├── Refeicao               # id, nome, descricao, preco, quantidade, disponibilidade
│   ├── Fila                   # id, senha, status, data/horas, FK cliente/refeicao/atendente
│   ├── Atendente              # id, FK utilizador, turno, estado
│   └── Relatorio              # id, tipo, data, formato, FK admin
├── DTOs/                 # Objetos de transferencia de dados
├── Interfaces/           # Contratos de repositorios e servicos
├── Repositories/         # Implementacoes de acesso a dados
├── Services/             # Logica de negocio (AuthService)
├── Data/                 # AppDbContext (EF Core)
└── Program.cs            # Configuracao e pipeline
```

### Padrao utilizado: **Repository Pattern**
- Controllers chamam Services/Repositories
- Repositories fazem acesso a dados via EF Core
- DTOs separam a camada de API das entidades
- Interfaces permitem injecao de dependencia

## Arquitetura do Frontend

```
frontend/src/app/
├── components/
│   ├── shared/
│   │   └── header/           # Barra de navegacao (tema, idioma, user menu)
│   ├── auth/
│   │   ├── login/            # Pagina de login
│   │   ├── register/         # Pagina de registo
│   │   └── recover-password/ # Recuperar senha (2 passos)
│   ├── home/                 # Pagina publica (estado da fila)
│   ├── client/
│   │   ├── meal-selection/   # Wizard de selecao de refeicao (3 passos)
│   │   └── queue-status/     # Acompanhar senha do cliente
│   ├── attendant/
│   │   └── dashboard/        # Gestao de fila do atendente
│   └── admin/
│       ├── dashboard/        # Estatisticas gerais
│       ├── user-management/  # Gestao de utilizadores
│       ├── meal-management/  # Gestao de refeicoes
│       ├── attendant-management/ # Gestao de atendentes
│       └── reports/          # Relatorios (CSV/PDF)
├── services/             # Servicos HTTP e estado global
│   ├── auth.service.ts       # Login, registro, JWT, perfil
│   ├── fila.service.ts       # CRUD da fila
│   ├── refeicao.service.ts   # CRUD de refeicoes
│   ├── utilizador.service.ts # CRUD de utilizadores
│   ├── atendente.service.ts  # CRUD de atendentes
│   ├── relatorio.service.ts  # Dashboard e exportacoes
│   ├── theme.service.ts      # Modo escuro/claro
│   └── idioma.service.ts     # PT/EN
├── guards/               # Protecao de rotas
│   ├── auth.guard.ts         # Verifica se esta logado
│   └── role.guard.ts         # Verifica o perfil do utilizador
├── interceptors/
│   └── auth.interceptor.ts   # Adiciona token JWT automaticamente
└── app.routes.ts         # Definicao de todas as rotas
```

### Padrao utilizado: **Standalone Components**
- Sem NgModules, cada componente e independente
- Lazy loading de todas as rotas
- Signals para estado reativo
- Inject() para injecao de dependencia

## Base de Dados

### Schema

```
UTILIZADORES
├── IdUtilizador (PK)
├── Nome
├── Email (UNIQUE)
├── Senha (bcrypt hash)
├── Telefone
├── TipoUsuario (Cliente | Atendente | Administrador)
├── Idioma (pt | en)
├── Tema (light | dark)
└── DataCriacao

REFEICOES
├── IdRefeicao (PK)
├── Nome
├── Descricao (tipo|categoria: ex "almoco|comida")
├── Preco
├── Quantidade
└── Disponibilidade

FILAS
├── IdFila (PK)
├── Senha (ex: A20260521-001)
├── Status (aguardando | chamada | atendida | cancelada)
├── DataEntrada
├── HoraChamada
├── HoraAtendimento
├── IdCliente (FK -> UTILIZADORES)
├── IdRefeicao (FK -> REFEICOES)
└── IdAtendente (FK -> ATENDENTES, nullable)

ATENDENTES
├── IdAtendente (PK)
├── IdUtilizador (FK -> UTILIZADORES, UNIQUE)
├── Turno (Manha | Tarde | Noite | Integral)
└── Estado (ativo | inativo)

RELATORIOS
├── IdRelatorio (PK)
├── Tipo
├── DataGeracao
├── Formato (PDF | CSV)
└── IdAdmin (FK -> UTILIZADORES)
```

### Seed Data
- 1 administrador (admin@sistema.com / Admin123!)
- 18 refeicoes (6 cafe comidas, 6 cafe bebidas, 3 almoco comidas, 3 almoco bebidas)

## Endpoints da API

### Auth
```
POST   /api/auth/register         # Registar utilizador
POST   /api/auth/login             # Login (retorna JWT)
POST   /api/auth/recuperar-senha   # Verificar se email existe
POST   /api/auth/redefinir-senha   # Redefinir senha
GET    /api/auth/perfil/{id}       # Obter perfil (Auth)
PUT    /api/auth/perfil/{id}       # Atualizar perfil (Auth)
```

### Utilizadores (Admin)
```
GET    /api/utilizadores           # Listar todos
GET    /api/utilizadores/{id}      # Obter por ID
GET    /api/utilizadores/tipo/{t}  # Filtrar por tipo
PUT    /api/utilizadores/{id}      # Atualizar
DELETE /api/utilizadores/{id}      # Eliminar
```

### Refeicoes
```
GET    /api/refeicoes              # Listar todas
GET    /api/refeicoes/disponiveis  # Listar disponiveis
GET    /api/refeicoes/{id}         # Obter por ID
POST   /api/refeicoes              # Criar (Admin)
PUT    /api/refeicoes/{id}         # Atualizar (Admin)
DELETE /api/refeicoes/{id}         # Eliminar (Admin)
```

### Fila
```
GET    /api/fila                   # Listar todas
GET    /api/fila/ativas            # Listar ativas (aguardando + chamada)
GET    /api/fila/status/{status}   # Filtrar por status
GET    /api/fila/{id}              # Obter por ID
GET    /api/fila/cliente/{id}      # Listar por cliente (Auth)
POST   /api/fila                   # Criar senha (Cliente)
PUT    /api/fila/{id}/chamar       # Chamar senha (Atendente)
PUT    /api/fila/{id}/confirmar    # Confirmar atendimento (Atendente)
PUT    /api/fila/{id}/cancelar     # Cancelar (Auth)
```

### Atendentes (Admin)
```
GET    /api/atendentes             # Listar todos
GET    /api/atendentes/ativos      # Listar ativos
GET    /api/atendentes/{id}        # Obter por ID
POST   /api/atendentes             # Associar utilizador existente
POST   /api/atendentes/criar-com-utilizador  # Criar user + atendente
PUT    /api/atendentes/{id}        # Atualizar
DELETE /api/atendentes/{id}        # Eliminar (apaga user tambem)
```

### Relatorios (Admin)
```
GET    /api/relatorios             # Listar todos
GET    /api/relatorios/{id}        # Obter por ID
GET    /api/relatorios/dashboard   # Estatisticas do dashboard
GET    /api/relatorios/export/csv  # Exportar CSV
GET    /api/relatorios/export/pdf  # Exportar PDF
```

## Estrategias Implementadas

### Seguranca
- **JWT Authentication** com expiracao de 24h
- **Role-based Authorization** (3 perfis distintos)
- **Password hashing** com BCrypt
- **Ownership check** - utilizadores so veem os proprios dados
- **CORS** configurado para aceitar apenas o frontend Angular

### Atualizacao em Tempo Real
- **Polling HTTP** a cada 5-10 segundos nas paginas de fila
- Utilizado em vez de WebSocket por simplicidade e suficiencia para o contexto

### Design UI
- **CSS Variables** para tema escuro/claro
- **Inter font** do Google Fonts
- **Mobile-first** com breakpoints em 768px e 480px
- **Cards com sombras** e border-radius de 14-16px
- **Status badges** com cores (amarelo=aguardando, verde=chamada, azul=atendida, vermelho=cancelada)

### Padroes de Codigo
- **Repository Pattern** no backend
- **Standalone Components** no frontend
- **Signals** para estado reativo no Angular
- **Functional Guards e Interceptors** (Angular 21)
- **Lazy Loading** de todos os componentes

## Credenciais Padrao

| Perfil | Email | Senha |
|--------|-------|-------|
| Administrador | admin@sistema.com | Admin123! |
| Cliente | maria@email.com | NovaSenha123 |
| Atendente | joao@refeitorio.com | Joao1234 |

## Como Executar

### Pre-requisitos
- Node.js v22+
- .NET 8.0 SDK
- SQL Server Express (localhost\SQLEXPRESS)

### Backend
```bash
cd backend
dotnet run --urls "http://localhost:5108"
```

### Frontend
```bash
cd frontend
ng serve --port 4200
```

### URLs
- Frontend: http://localhost:4200
- Backend API: http://localhost:5108/api
- Swagger: http://localhost:5108/swagger
