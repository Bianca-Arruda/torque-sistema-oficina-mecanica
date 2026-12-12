# Torque - Sistema de Gestão para Oficina Mecânica

<p align="center">
  <img src="backend/Assets/logo-torque.png" alt="Logo do Torque" width="30" height="30">
</p>

<p align="center">
  Sistema web desenvolvido para auxiliar no gerenciamento das atividades de uma oficina mecânica, desde o cadastro de clientes e veículos até o acompanhamento de serviços e estoque.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/.NET-8.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/Next.js-000000?style=for-the-badge&logo=next.js&logoColor=white" />
  <img src="https://img.shields.io/badge/Tailwind_CSS-38B2AC?style=for-the-badge&logo=tailwindcss&logoColor=white" />
  <img src="https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white" />
</p>

---

## Visão geral do sistema

> **Página Inicial:** Tela inicial do sistema web.

<div align="center">
  <img src="docs/images/pagina-inicial.png" alt="Tela inicial do sistema" width="90%"/>
</div>

> **Login:** Tela de autenticação dos colaboradores, com acesso por credenciais provisórias e redefinição de senha no primeiro acesso.

<div align="center">
  <img src="docs/images/login.png" alt="Tela de Login do Sistema Torque" width="30%"/>
</div>

> **Menu de Navegação (Sidebar):** Barra lateral que reúne os acessos aos módulos do sistema.

<div align="center">
  <img src="docs/images/sidebar.png" alt="Menu lateral do Sistema Torque" width="30%"/>
</div>

> **Dashboard Executivo:** Painel com indicadores da oficina, gráficos de agendamentos e ordens de serviço, próximos compromissos e alertas de estoque.

<div align="center">
  <img src="docs/images/dashboard.png" alt="Dashboard do Sistema Torque" width="50%"/>
</div>


## Sobre o projeto

O Torque é um sistema web para gerenciamento de oficinas mecânicas, desenvolvido como projeto acadêmico nas disciplinas de Projetos de Sistemas Computacionais I e II.

Na primeira etapa, o trabalho envolveu a documentação e a modelagem do sistema. Na etapa seguinte, foi desenvolvida a aplicação, com backend em C# e .NET e frontend em Next.js.

O sistema reúne funcionalidades para organizar informações de clientes, veículos, funcionários, fornecedores, peças em estoque, agendamentos e ordens de serviço. Também possui diferentes níveis de acesso, de acordo com o cargo do usuário.

## Funcionalidades

### Dashboard

O painel inicial apresenta informações sobre a movimentação da oficina, como:

- Agendamentos do dia e seus respectivos status.
- Ordens de serviço em andamento.
- Veículos que estão na oficina.
- Quantidade de clientes cadastrados.
- Gráficos de agendamentos e ordens de serviço.
- Próximos agendamentos.
- Avisos sobre itens com estoque baixo ou crítico.

### Gestão de usuários e equipe

O sistema possui três tipos de usuários: Atendente, Gerente e Mecânico. As informações e opções disponíveis variam de acordo com o cargo.

- Cadastro de colaboradores pelo gerente.
- Definição do cargo de cada funcionário.
- Envio de credenciais provisórias e link de acesso.
- Solicitação de alteração da senha no primeiro acesso.
- Painéis com informações relacionadas às atividades de cada função.

### Cadastros e gerenciamento

O sistema possui módulos para organizar os principais registros da oficina:

- **Clientes:** cadastro e consulta de informações, veículos e histórico de atendimentos.
- **Veículos:** registro de marca, modelo, ano, placa e proprietário, com consulta ao histórico de serviços.
- **Funcionários:** cadastro de dados pessoais e informações de contato.
- **Fornecedores:** cadastro de empresas fornecedoras e consulta aos itens associados.
- **Estoque:** controle de peças, códigos, quantidades, preços e fornecedores.
- **Agendamentos:** registro de serviços, datas, horários, clientes e veículos.
- **Ordens de serviço:** acompanhamento dos serviços, responsáveis, prazos, valores, observações e pagamentos.

As tabelas também contam com recursos de busca, filtros e paginação. Conforme o módulo, é possível editar, excluir, imprimir ou gerar arquivos PDF dos registros.

### Relatórios e histórico

O sistema permite consultar informações registradas nos módulos e gerar documentos em PDF. Também é possível visualizar históricos relacionados aos veículos e clientes, facilitando a consulta de serviços e agendamentos anteriores.

### Configurações e conta

- Alteração de dados do perfil, como nome, telefone e foto.
- Alteração de senha.
- Configuração de notificações automáticas pelo WhatsApp.
- Notificações relacionadas a ordens de serviço e situações de estoque.

## Tecnologias utilizadas

### Backend

| Tecnologia | Utilização |
|---|---|
| C# | Linguagem utilizada no desenvolvimento do backend. |
| .NET 8 / ASP.NET Core Web API | Desenvolvimento da API e dos serviços do sistema. |
| Entity Framework Core | Mapeamento e comunicação com o banco de dados. |
| Migrations | Controle das alterações na estrutura do banco de dados. |
| AutoMapper | Mapeamento entre objetos utilizados na aplicação. |
| JWT | Autenticação dos usuários por tokens. |

### Frontend

| Tecnologia | Utilização |
|---|---|
| Next.js | Estrutura da aplicação web. |
| React | Construção dos componentes e das interfaces. |
| Tailwind CSS | Estilização das páginas e componentes. |
| Radix UI / componentes inspirados no shadcn/ui | Elementos de interface, como modais e componentes interativos. |

### Integrações e ferramentas

- **Asaas:** integração relacionada a pagamentos e webhooks.
- **WhatsApp:** envio de notificações.
- **Docker:** ferramenta utilizada no ambiente do projeto.

A estrutura interna de cada pasta pode variar conforme a organização dos módulos e componentes da aplicação.

## Como executar localmente

### Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js (versão LTS)](https://nodejs.org/)
- Banco de dados configurado para o backend.
- Git.

### 1. Backend

Abra um terminal na pasta do backend:

```bash
cd backend
```

Restaure os pacotes:

```bash
dotnet restore
```

Configure as variáveis e os dados de conexão necessários para o ambiente local. Em seguida, aplique as migrations do Entity Framework Core:

```bash
dotnet ef database update
```

Execute a API:

```bash
dotnet run
```

### 2. Frontend

Abra outro terminal na pasta do frontend:

```bash
cd frontend
```

Instale as dependências:

```bash
npm install
```

Configure o arquivo `.env.local` com o endereço da API backend, conforme a variável esperada pela aplicação.

Inicie o ambiente de desenvolvimento:

```bash
npm run dev
```

Acesse o endereço local informado pelo Next.js no terminal, normalmente `http://localhost:3000`.

## Autoria

**Bianca Ribeiro Vidal de Arruda**

Projeto acadêmico desenvolvido nas disciplinas de Projetos de Sistemas Computacionais I e II, nos períodos 2025.2 e 2026.1.
