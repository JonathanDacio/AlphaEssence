# 🏗️ Arquitetura do AlphaEssence (Baseada no SaphiraTerror)

A arquitetura do **AlphaEssence** segue os princípios estruturais da **Clean Architecture**, a mesma baseada no projeto de referência *SaphiraTerror*. O projeto é dividido em camadas distintas para garantir separação de responsabilidades, manutenibilidade e facilidade de testes. 

O fluxo principal (Backend e Banco de Dados) é composto da seguinte forma:

---

## 1. 📂 Camada de Dados na Prática (AlphaEssence.Infrastructure)
Esta é a camada responsável por conversar com o banco de dados (SQL Server via Entity Framework Core). Toda a tradução entre as regras do sistema e as tabelas reais acontece aqui.

- `Persistence/AlphaEssenceContext.cs`: O coração do banco. Mapeia suas entidades de domínio (como `Produto`, `Categoria`) para tabelas no banco de dados relacional.
- `Migrations/`: O histórico de versões do seu banco de dados. Qualquer alteração estrutural no código gera um script de migração para manter o banco sincronizado de forma segura.
- `Repositories/`: Contém as classes que fazem o trabalho pesado (CRUD). Em vez de espalhar lógicas de banco (LINQ) pelos controllers, os repositórios centralizam os comandos de Add, Update, Delete e buscas.
- `Persistence/ContextSeed.cs`: Arquivo crucial que roda quando a aplicação sobe pela primeira vez para preencher o banco com os dados iniciais essenciais (ex: permissões, roles e os primeiros usuários `Admin`/`Gerente`).

---

## 2. 🧬 O Esqueleto do Domínio (AlphaEssence.Domain)
A base principal que não depende de nenhuma outra camada. O *Infrastructure* e *Application* olham para esta camada para saber o formato das coisas.

- `Entities/`: Classes C# puras que representam o negócio e as tabelas do banco (ex: `Produto.cs`, `Categoria.cs`, `Pedido.cs`). Elas guardam regras de negócios intrínsecas e não sabem que o banco de dados ou a web existem.

---

## 3. 🧠 O Cérebro do Backend (AlphaEssence.Application)
Aqui vive a regra de negócio orquestrada. Essa camada atua como a "ponte" entre o Banco de Dados (*Infrastructure*) e as portas de entrada (*Web* ou *Api*).

- `Dtos/`: (*Data Transfer Objects*) São modelos enxutos que trafegam informações para e da API/Web. Quando um produto é criado, usa-se um DTO com dados específicos em vez de trafegar a entidade inteira do banco, protegendo propriedades internas.
- `Services/`: Onde a "mágica" e lógicas de negócios acontecem. Por exemplo: "Antes de finalizar o carrinho, verifique o estoque e calcule os descontos".
- `Interfaces/` (Abstractions): Contém os contratos. Avisa para o sistema o que ele precisa fazer (ex: `IPedidoRepository`), delegando a obrigatoriedade da implementação real (os detalhes técnicos do SQL) para o *Infrastructure*.

---

## 4. 🚪 As Portas de Entrada (AlphaEssence.Web & AlphaEssence.Api)
É o ponto de contato com o usuário ou sistemas externos (Front-end, Mobile ou integrações). 

- `AlphaEssence.Web`: O projeto MVC principal. Renderiza as telas em HTML (Razor Views). Foi rigidamente separado:
  - `Controllers/`: Lógicas da vitrine da loja (ex: `HomeController` e `CarrinhoController`).
  - `Areas/Admin/`: Um "mini-projeto" interno, isolando totalmente as interfaces administrativas (Dashboards, Relatórios, CRUD de produtos).
- `AlphaEssence.Api`: Caso necessário expor os dados para um App Mobile, tem seu próprio projeto focado apenas em retornar JSON. Controllers baseados em token limpos sem Views amarradas.

### Segurança Integrada:
- **Claims-based Authorization**: Implantado através do `Program.cs`, políticas rigorosas de validação de `Claims` são aplicadas (ex: `[Authorize(Policy="PodeCriarProduto")]`) garantindo segurança por ação específica e não mais apenas por papéis ("Roles") genéricos.

---

## 🔄 Resumo do Caminho de um Dado (Ex: Comprar Produto)

1. O cliente clica em "Comprar" na **Web** (`CarrinhoController`).
2. O **Controller** analisa os dados submetidos pelo formulário Web (através de `ViewModels` ou `DTOs`) e os entrega para os **Services** na `Application`, pedindo a efetivação da compra.
3. A **Application** processa a regra de faturamento do pedido e confere o estoque, transformando a requisição numa transação para entidades do `Domain` (`Pedido.cs`). E enfim, demanda que o `Repository` o grave.
4. O `Repository` (lá na **Infrastructure**) recebe a entidade e através do `AlphaEssenceContext` gera o comando físico do banco (SQL Server).
5. Tudo retorna até a **Web**, mostrando um feedback limpo usando o Layout MVC.
