# 🚀 Alpha Essence

> **Versão 3.0** — Loja Virtual e Painel de Gerenciamento.

O **AlphaEssence** é uma aplicação web robusta, focada em e-commerce e processos gerenciais. O projeto foi construído seguindo os princípios de **Clean Architecture**, **SOLID** e **DDD (Domain-Driven Design)** para garantir escalabilidade, segurança e manutenibilidade.

-----

## 🏛 Arquitetura do Projeto

A solução foi desenhada para separar responsabilidades e facilitar a evolução independente de cada módulo.

A solução é composta por 5 camadas principais:

| Projeto | Responsabilidade |
| :--- | :--- |
| **1. Domain** | Núcleo do sistema. Contém as entidades (`Produto`, `Categoria`, `Usuario`) e regras de negócio puras. Sem dependências externas. |
| **2. Application** | Casos de uso, DTOs, interfaces de Repositórios/Serviços e orquestração de regras de negócio. |
| **3. Infrastructure** | Implementação de acesso a dados (EF Core mapeando SQL Server), Migrations e injeção de infraestrutura. |
| **4. Api** | Endpoints RESTful, focado em retorno JSON para consumo externo. |
| **5. Web** | Interface do usuário (MVC), Loja Pública e uma separação completa utilizando `Areas` para o Dashboard Administrativo. |

-----

## 🚀 Tecnologias Utilizadas

  * **Backend:** C# .NET 
  * **ORM:** Entity Framework Core (SQL Server)
  * **Auth:** ASP.NET Core Identity (Claims-based Authorization / JWT)
  * **Frontend:** ASP.NET MVC, Razor Views, Bootstrap 
  * **Arquitetura:** Clean Architecture com DI (Dependency Injection)

-----

## ⚙️ Configuração e Execução

Siga os passos abaixo para rodar o projeto em sua máquina local.

### Pré-requisitos

  * SDK do .NET atualizado
  * SQL Server (LocalDB ou instância dedicada)

### 1\. Clonar e Restaurar

```bash
git clone <url-do-seu-repositorio-alpha-essence>
cd AlphaEssence
dotnet restore
```

### 2\. Configurar Banco de Dados

O projeto utiliza **Migrations** e um **Seeder** automático de contexto (`ContextSeed`). Certifique-se de que a Connection String no `appsettings.Development.json` (na Web ou API) aponta para o seu servidor SQL.

Aplique as migrations e popule o banco:

```bash
# Na raiz da solução utilizando o projeto Web como startup
dotnet ef database update -p AlphaEssence.Infrastructure -s AlphaEssence.Web
```

### 3\. Rodar a Aplicação

Para utilizar a interface completa com telas instancie o projeto Web.

**Terminal (Frontend - Web):**

```bash
dotnet run --project AlphaEssence.Web
# Acesse pelo endereço local gerado pelo Kestrel (usualmente https://localhost:5001)
```

-----

## 👥 Perfis de Acesso (Login)

O sistema de seeding (`ContextSeed`) inicializa usuários no banco de dados para facilitar os testes se não existirem:

| Perfil | Email Padrão | Permissões |
| :--- | :--- | :--- |
| **Admin** | `admin@alphaessence.com` (Verificar Seed) | Acesso total a `Area` administrativa, Controle de Produtos e Gestão. |
| **Gerente** | `gerente@alphaessence.com` (Verificar Seed) | Gestão de itens específicos de loja sem poderes drásticos de configuração. |
| **Cliente** | (Registrado na loja) | Uso da vitrine, carrinho e fechamento de pedidos. |

*(Nota: senhas provisórias e emails exatos são gravados no método de seeding da base)*

-----

## 📂 Estrutura de Pastas

```bash
AlphaEssence/
├── AlphaEssence.Api/            # Entry point alternativo em JSON 
├── AlphaEssence.Application/    # Regras de Negócio e Interfaces/DTOs
├── AlphaEssence.Domain/         # Entidades Principais e Domínio
├── AlphaEssence.Infrastructure/ # Banco de Dados, EF Core, Repositórios Reais
├── AlphaEssence.Web/            # Frontend MVC Público e Admin (Areas)
└── AlphaEssence.sln             # Arquivo da Solução
```

-----

**Alpha Essence** © Desenvolvido utilizando as melhores práticas do mercado em .NET.
