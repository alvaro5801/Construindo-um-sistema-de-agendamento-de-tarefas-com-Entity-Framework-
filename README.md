# Gerenciador de Tarefas com .NET e Entity Framework

![.NET](https://img.shields.io/badge/.NET-8-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-11-239120?style=for-the-badge&logo=c-sharp&logoColor=white)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server&logoColor=white)

## 📝 Descrição do Projeto

Este projeto é uma API RESTful para gerenciamento de tarefas, desenvolvida como parte de um estudo prático sobre tecnologias do ecossistema .NET. A aplicação permite criar, listar, atualizar e deletar tarefas, organizando a rotina do usuário de forma simples e eficiente.

O desenvolvimento foi realizado com o auxílio de uma IA Parceira de Programação, explorando desde conceitos de Arquitetura Limpa até a implementação final em uma arquitetura monolítica simplificada.

## ✨ Funcionalidades

-   **Cadastro de Tarefas:** Adicionar novas tarefas com título e descrição.
-   **Listagem de Tarefas:** Visualizar todas as tarefas cadastradas.
-   **Busca por ID:** Obter os detalhes de uma tarefa específica.
-   **Atualização de Tarefas:** Modificar o título, descrição ou marcar uma tarefa como concluída.
-   **Exclusão de Tarefas:** Remover uma tarefa do sistema.

## 🚀 Tecnologias Utilizadas

-   **.NET 8:** Framework principal para a construção da aplicação.
-   **ASP.NET Core:** Para a criação da API RESTful.
-   **Entity Framework Core:** ORM para o mapeamento objeto-relacional e comunicação com o banco de dados.
-   **SQL Server:** Sistema de gerenciamento de banco de dados para persistência dos dados.
-   **Git & GitHub:** Para versionamento de código e compartilhamento do projeto.

## 🏛️ Arquitetura

A versão final do projeto adota uma **arquitetura monolítica**, onde todas as responsabilidades (Controllers, Models e acesso a Dados) residem em um único projeto de API. Esta abordagem foi escolhida pela simplicidade e rapidez no desenvolvimento, ideal para aplicações de pequeno a médio porte.

O diagrama abaixo ilustra o fluxo da aplicação:

```mermaid
graph TD
    subgraph "Arquitetura Monolítica do Gerenciador de Tarefas"
        style A fill:#f9f,stroke:#333,stroke-width:2px
        style B fill:#bbf,stroke:#333,stroke-width:2px
        style D fill:#ccf,stroke:#333,stroke-width:2px
        style E fill:#f8d,stroke:#333,stroke-width:2px

        A[Usuário / Cliente API] -- Requisição HTTP --> B{TarefasController.cs};
        B -- Usa via Injeção de Dependência --> D[TarefaContext.cs];
        D -- Traduz C# para SQL com EF Core --> E(Banco de Dados SQL Server);
    end
