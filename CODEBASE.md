# 🩸 Alpha Essence - CODEBASE & Estrutura do Projeto

Este documento detalha o mapeamento estrutural e a arquitetura do projeto AlphaEssence (Versão 3.0), focado num catálogo e gerenciamento de loja fitness em `.NET 8/9`.

A solução utiliza **Clean Architecture**, dividindo a aplicação em camadas bem definidas para isolar regras de negócio, infraestrutura, acessos via API REST e visualização via interfaces em MVC.

---

## 🏛 Arquitetura em Camadas (Pastas)

A hierarquia da solução é composta pelos seguintes projetos centrais:

### 1. AlphaEssence.Domain (Núcleo do Sistema)
Contém as **Entities** e o modelo de dados de negócio, representando o coração da aplicação sem nenhuma dependência externa (frameworks Web ou banco de dados).
- **Entities/**: Classes puras que representam os modelos (ex: `Produto`, `Categoria`, `Usuario`). Elas não possuem lógica de infraestrutura.

### 2. AlphaEssence.Application (Casos de Uso)
Responsável pelas regras de aplicação e como o sistema realiza suas funções. Exige injeção de dependências provenientes de Infraestrutura.
- **Interfaces / Abstractions/**: Declara as _Interfaces_ que definem os contratos (ex: `IProdutoRepository`).
- **DTOs/**: (Data Transfer Objects) Estruturas leves usadas para tráfego entre Cliente (API ou MVC) e o domínio.
- **Services/**: Onde ficam os Serviços da aplicação contendo as regras de negócio orquestradas.

### 3. AlphaEssence.Infrastructure (Dados e Impl. Técnicas)
Detém o poder de conexão com mundos externos (Banco de dados, E-mails, Identity).
- **Persistence/**: 
  - `AlphaEssenceContext.cs`: O coração atrelado ao Entity Framework Core mapeando o banco de dados.
  - **Migrations/**: Histórico do EF Core versionando as tabelas e o esquema (SQL Server).
  - **ContextSeed.cs / Seed/**: Componentes que rodam no startup para inicializar o banco com os dados padrões e `Roles` essenciais.
- **Repositories/**: Aqui as interfaces criadas no projeto Application se tornam código real e executam o CRUD via EF Core.
- `DependencyInjection.cs`: Arquivo vital que registra todas as implementações nos Contêineres de Injeção de Dependências.

### 4. AlphaEssence.Api (Backend / Headless REST)
Ponto de entrada focado puramente em dados e JSON (para integrações ou mobile).
- **Controllers/**: Onde cada entidade endpoint RESTful reside.
- `Program.cs`: Configuração extensa de pipeline, CORS, Swagger UI e autenticação Baseada em Tokens (JWT/Bearer).
- `appsettings.json`: Guarda as _ConnectionStrings_ gerais.

### 5. AlphaEssence.Web (Frontend MVC & Dashboard)
A interface principal de consumo e navegação do cliente e administração.
- **Areas/**: Organiza em módulos isolados. Contém a área `Admin` que funciona como um "projeto" interno para gerenciar relatórios, CRUDs e Dashboards administrativos separando-a completamente do site público.
- **Controllers/**: Controladores que retornam as `.cshtml` views do e-commerce (Home, Carrinho, Produtos).
- **Views/**: As telas renderizadas (Razor).
- **Models / ViewModels/**: Classes específicas do MVC para manipular dados recebidos via Forms.
- **Extensions / Helpers/**: Métodos extensores que ajudam na visualização ou formatação de dados.
- **wwwroot/**: A base estática para `css`, `js`, e `lib/` (plugins) além das imagens dos produtos.

---

## 🔗 Fluxo de Execução Típico

1. **Requisição do Cliente:** Um usuário pela interface `AlphaEssence.Web` tenta criar um novo produto no painel admin.
2. **Controller (Web):** O `Controller` do Web processa o form via POST, mapeia para um ViewModel/DTO.
3. **App/Infra:** Repositórios da `Infrastructure` ou `Services` da `Application` são injetados para validar a regra. O Entity Framework Core mapeia os objetos de domínio.
4. **Persistence:** EF Core faz as querys (LINQ converte para SQL) e grava as mudanças.
5. **Resposta:** A resposta volta finalizando a operação de sucesso e exibindo a `View` ou um `Redirect`.

---

## 🛠 Padrões Identificados e Decisões Arquiteturais
* **Injeção de Dependência**: Feita de maneira distribuída chamando extensões `DependencyInjection.cs` da camada `Infrastructure` para não poluir o `Program.cs`.
* **Segurança Baseada em Claims**: Validada dentro do MVC/API garantindo que apenas usuários com as diretrizes e permissões certas acessem as áreas de configuração (Substituição de Roles para Claims-based Authorization).
* **Separação de Áreas**: A criação de `[Area("Admin")]` modulariza completamente o código administrativo da vitrine pública.
