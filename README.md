# Top Agenda — API

Backend do **Top Agenda**, um SaaS de agendamentos para barbearias e salões: gestão de clientes, funcionários, serviços, estoque, assinaturas, pagamentos e notificações via WhatsApp.

> Repositório do **backend**. O frontend vive em um repositório separado: `BarbaAgenda_PORTAL`.

---

## 🧱 Arquitetura

API construída em **.NET 8** com arquitetura em camadas, dependência em via única (API → BLL → DAL → DAO):

```
HTTP Request
    │
    ▼
BarbaAgenda.API   (Controllers, JWT, Swagger, Program.cs)
    │
    ▼
BarbaAgenda.BLL   (Regras de negócio, serviços, relatórios, S3/R2, imagens)
    │
    ▼
BarbaAgenda.DAL   (Repositórios, AutoMapper)
    │
    ▼
BarbaAgenda.DAO   (DbContext, EF Core, Identity, PostgreSQL)
    ▲
    │
BarbaAgenda.DTO   (contratos compartilhados entre todas as camadas)
```

| Projeto | Responsabilidade |
|---|---|
| **BarbaAgenda.API** | Controllers REST, autenticação JWT, Swagger/OpenAPI, Docker |
| **BarbaAgenda.BLL** | Lógica de negócio, geração de relatórios (PDF via PuppeteerSharp), processamento de imagem, integração S3/R2, envio de WhatsApp |
| **BarbaAgenda.DAL** | Repository pattern, mapeamento AutoMapper (Entity ↔ DTO) |
| **BarbaAgenda.DAO** | `DbContext`, entidades EF Core, ASP.NET Core Identity, migrations, PostgreSQL |
| **BarbaAgenda.DTO** | Objetos de transferência de dados, sem lógica de negócio |
| **BarbaAgenda.XUnitTest** | Testes automatizados |

**Regras de dependência:**
- DAO e DTO nunca referenciam BLL ou API
- DAL nunca referencia API
- BLL nunca acessa o DbContext diretamente — somente via interfaces do DAL

---

## 🚀 Stack Tecnológica

| Categoria | Tecnologia |
|---|---|
| Runtime | .NET 8 / ASP.NET Core |
| Banco de dados | PostgreSQL (via Npgsql.EntityFrameworkCore.PostgreSQL) |
| ORM | Entity Framework Core 8 |
| Autenticação | ASP.NET Core Identity + JWT Bearer |
| Mapeamento | AutoMapper |
| Documentação da API | Swagger / Swashbuckle |
| Armazenamento de arquivos | AWS S3 / Cloudflare R2 |
| Processamento de imagem | SixLabors.ImageSharp |
| Geração de PDF | PuppeteerSharp |
| Requisições HTTP externas | RestSharp |
| Pagamentos | Asaas (cobranças, assinaturas, webhooks) |
| E-mail transacional | Brevo |
| Notificações | WhatsApp Business API (Meta) |
| Containerização | Docker |
| Testes | xUnit |

---

## ✨ Funcionalidades

- **Autenticação e autorização** — login com JWT, controle de roles/perfis
- **Multiempresa** — gestão de empresas (barbearias/salões) cadastradas na plataforma
- **Agendamentos** — criação, edição e controle de horários de atendimento
- **Clientes** — cadastro e histórico de clientes
- **Funcionários** — cadastro, disponibilidade de horários e bloqueios de agenda
- **Serviços** — catálogo de serviços por funcionário
- **Produtos e estoque** — controle de produtos e movimentação de estoque
- **Programa de fidelidade** — regras de fidelidade e acompanhamento por cliente
- **Planos e assinaturas** — gestão de planos SaaS e assinaturas dos clientes da plataforma
- **Pagamentos** — integração com Asaas (cobrança e webhook de confirmação)
- **Relatórios** — geração de relatórios em PDF
- **Notificações via WhatsApp** — envio de mensagens/lembretes via WhatsApp Business API
- **CEP** — consulta de endereço por CEP
- **Dashboard** — indicadores e métricas do negócio

---

## 📂 Estrutura de Controllers (API)

```
AgendamentoController            AssinaturaController
AutenticacaoController           CepController
ClienteController                DashboardController
EmpresaController                FidelidadeClienteController
FuncionarioController            FuncionarioBloqueioController
FuncionarioDisponibilidadeController   FuncionarioServicoController
MovimentacaoEstoqueController    PagamentoController
PerfilController                 PlanoController
ProdutoController                RegraFidelidadeController
RelatorioController               RoleController
ServicoController                UsuarioController
WebhookController                WhatsappController
```

---

## ⚙️ Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL](https://www.postgresql.org/download/) (local ou remoto)
- [Docker](https://www.docker.com/) (opcional, para containerização)

---

## 🔧 Configuração

1. **Clone o repositório**

   ```bash
   git clone <url-do-repositorio>
   cd BarbaAgenda
   ```

2. **Crie o arquivo de configuração**

   Copie o template de exemplo e preencha com suas credenciais locais:

   ```bash
   cp BarbaAgenda.API/appsettings.example.json BarbaAgenda.API/appsettings.json
   ```

   Preencha os campos necessários:

   | Seção | Descrição |
   |---|---|
   | `ConnectionStrings.DefaultConnection` | String de conexão PostgreSQL |
   | `AuthToken` | Chave secreta, issuer, audience e expiração do JWT |
   | `Encriptador.ChaveSecreta` | Chave usada para criptografia interna |
   | `Configuracao` | Credenciais Asaas (pagamentos) e Brevo (e-mail) |
   | `Whatsapp` | Credenciais da WhatsApp Business API (Meta) |
   | `R2` | Credenciais do bucket Cloudflare R2 (armazenamento de arquivos) |

   > ⚠️ **Nunca commite `appsettings.json` com credenciais reais.** O arquivo já está no `.gitignore`. Use variáveis de ambiente em produção sempre que possível.

3. **Restaure os pacotes**

   ```bash
   dotnet restore
   ```

4. **Aplique as migrations**

   ```bash
   dotnet ef database update --project BarbaAgenda.DAO --startup-project BarbaAgenda.API
   ```

5. **Execute a API**

   ```bash
   dotnet run --project BarbaAgenda.API
   ```

   O Swagger ficará disponível em `https://localhost:<porta>/swagger`.

---

## 📜 Comandos úteis

```bash
# Build da solução
dotnet build

# Rodar a API
dotnet run --project BarbaAgenda.API

# Rodar os testes
dotnet test BarbaAgenda.XUnitTest

# Criar uma nova migration
dotnet ef migrations add <NomeDaMigration> --project BarbaAgenda.DAO --startup-project BarbaAgenda.API

# Aplicar migrations no banco
dotnet ef database update --project BarbaAgenda.DAO --startup-project BarbaAgenda.API

# Restaurar pacotes NuGet
dotnet restore
```

---

## 🐳 Docker

A API possui um `Dockerfile` em `BarbaAgenda.API/`. Para construir a imagem:

```bash
docker build -t topagenda-api -f BarbaAgenda.API/Dockerfile .
```

---

## 📐 Padrões de código

- Uso de `async/await` em toda a aplicação — sem chamadas bloqueantes
- Controllers nunca retornam entidades do EF diretamente — sempre via DTO
- Todo mapeamento Entity ↔ DTO passa por perfis do AutoMapper (camada DAL)
- Validação de regras de negócio fica nos serviços da BLL, não nos controllers
- Acesso a dados sempre via repositórios do DAL — BLL nunca chama o `DbContext` diretamente
- Migrations nunca são editadas manualmente após criadas — sempre gerar uma nova

---

## 🔗 Projeto relacionado

- **Frontend (Top Agenda Portal):** repositório separado `BarbaAgenda_PORTAL` — React + TypeScript + Vite
