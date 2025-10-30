# 📚 Documentação do Aprendizado - Curso de IA

**Projeto:** CoffeeShop - Assistente Virtual para Cafeteria
**Curso:** Balta.io - Inteligência Artificial
**Data de Início:** 28 de outubro de 2025
**Desenvolvedor:** Silvio

## 🎯 Objetivo do Projeto

Desenvolvimento de um assistente virtual inteligente para uma cafeteria chamada **CoffeeShop**, utilizando tecnologias modernas de IA e integração com modelos de linguagem local através do **Ollama**.

## 🛠️ Stack Tecnológica

### Backend
- **.NET 9.0** - Framework principal
- **ASP.NET Core Web API** - API RESTful
- **Microsoft Semantic Kernel** - Orquestração de IA
- **Ollama Connector** - Integração com modelos locais
- **Entity Framework Core 9.0** - ORM e acesso a dados
- **SQLite** - Banco de dados local
- **Swagger/OpenAPI** - Documentação automática da API
- **CORS** - Cross-Origin Resource Sharing
- **C#** - Linguagem de programação

### Dependências Principais
```xml
<PackageReference Include="Microsoft.SemanticKernel.Connectors.Ollama" Version="1.66.0-alpha" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="9.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Design" Version="9.0.0" />
```

### Ferramentas de Desenvolvimento
- **Visual Studio Code** - IDE
- **Git** - Controle de versão
- **PowerShell** - Terminal

## 📁 Estrutura do Projeto

```
CoffeeShop/
├── 📄 Program.cs              # Ponto de entrada da aplicação
├── 📄 CoffeeShop.csproj       # Configurações do projeto
├── 📄 appsettings.json        # Configurações da aplicação
├── 📄 appsettings.Development.json
├── � coffeeshop.db          # Banco de dados SQLite
├── �📁 Configuration/
│   └── 📄 ApiSettings.cs      # Classe de configuração da API
├── 📁 Controllers/
│   └── 📄 Mensagens.cs        # Controller principal do chat
├── 📁 Data/
│   └── 📄 AppDbContext.cs     # Contexto do Entity Framework
├── 📁 Models/
│   ├── 📄 ChatModel.cs        # Modelo de chat
│   └── 📄 ChatMessageModel.cs # Modelo de mensagem
├── 📁 Migrations/             # Migrações do Entity Framework
│   ├── 📄 20251030003452_InitialCreate.cs
│   ├── 📄 20251030003452_InitialCreate.Designer.cs
│   └── 📄 AppDbContextModelSnapshot.cs
├── 📁 Extensions/
│   └── 📄 AuthorRoleExtension.cs # Extensões para mapping
├── 📁 Prompts/
│   └── 📄 SystemPrompt.cs     # Prompts do sistema
├── 📁 Properties/
│   └── 📄 launchSettings.json # Configurações de execução
├── 📁 doc/                    # Documentação
│   ├── 📄 README.md          # Esta documentação
│   └── 📄 objetivo final pra constriuir.md
├── 📁 bin/                    # Binários compilados
└── 📁 obj/                    # Arquivos temporários
```

## 🧠 Conceitos de IA Aprendidos

### 1. **Semantic Kernel**
- Framework da Microsoft para orquestração de IA
- Integração simplificada com diferentes provedores de IA
- Gerenciamento de prompts e contexto

### 2. **Ollama Integration**
- Execução local de modelos de linguagem
- Connector específico do Semantic Kernel para Ollama
- Configuração através de endpoints locais

### 3. **System Prompts**
- Definição de comportamento e personalidade do assistente
- Limitações de resposta (500 caracteres)
- Controle de confiança (90% de certeza)

### 4. **Web API Architecture**
- Controllers para endpoints HTTP
- Swagger para documentação automática
- CORS para requisições cross-origin
- Configuration Pattern para settings

### 5. **Dependency Injection**
- Registro de serviços no container DI
- Injeção do Semantic Kernel
- Configuração de ApiSettings

## 🔧 Configuração Atual

### Program.cs - Web API Completa
```csharp
using Microsoft.SemanticKernel;
using CoffeeShop.Configuration;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure ApiSettings
builder.Services.Configure<ApiSettings>(
    builder.Configuration.GetSection(nameof(ApiSettings)));

var apiSettings = builder.Configuration
    .GetSection(nameof(ApiSettings))
    .Get<ApiSettings>() ?? throw new InvalidOperationException("ApiSettings configuration is required");

// Configuração do Ollama Chat Completion
builder.Services.AddOllamaChatCompletion(
    modelId: apiSettings.ModelId,
    endpoint: new Uri(apiSettings.BaseUrl));

// Registro do Kernel
builder.Services.AddTransient(sp => new Kernel(sp));

var app = builder.Build();

// Configure pipeline
app.UseCors();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
```

### ApiSettings.cs - Configuração Tipada
```csharp
namespace CoffeeShop.Configuration;

public class ApiSettings
{
    public string BaseUrl { get; set; } = string.Empty;
    public string ModelId { get; set; } = string.Empty;
}
```

### appsettings.json - Configurações
```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:11434",
    "ModelId": "gpt-oss:120b-cloud"
  }
}
```

### System Prompt
```csharp
public static string Default = @"Você é um assistente virtual para uma cafeteria chamada CoffeeShop." +
                    "A resposta deve sempre conter menos que 500 caracteres." +
                    "Só me responda se você tiver 90% de certeza da resposta. Caso contrário, diga que não sabe a resposta.";
```

## 🌐 URLs e Endpoints Disponíveis

### Desenvolvimento Local
- **API Base URL:** `https://localhost:7275`
- **HTTP URL:** `http://localhost:5245`
- **Swagger UI:** `http://localhost:5245/swagger`

### Endpoints da API

#### Controller: Mensagens
| Método | Endpoint | Descrição | Payload |
|--------|----------|-----------|---------|
| `POST` | `/Mensagens/enviar` | Envia mensagem para IA | `{ "mensagem": "texto" }` |
| `GET` | `/Mensagens/listar` | Lista todas as mensagens | - |
| `GET` | `/Mensagens/listar/{chatId}` | Lista mensagens por chat | - |

#### Exemplos de Uso

**Enviar mensagem:**
```bash
curl -X POST "http://localhost:5245/Mensagens/enviar" \
     -H "Content-Type: application/json" \
     -d "\"Olá, qual é o cardápio?\""
```

**Resposta esperada:**
```json
{
  "resposta": "Olá! Nosso cardápio inclui diversos tipos de café...",
  "chatId": "52E43E0A-3B83-4311-BA12-84EDB3549D10"
}
```

**Listar mensagens:**
```bash
curl -X GET "http://localhost:5245/Mensagens/listar"
```

### Configurações de CORS
- **AllowAnyOrigin:** Permite requisições de qualquer domínio
- **AllowAnyMethod:** GET, POST, PUT, DELETE, etc.
- **AllowAnyHeader:** Todos os cabeçalhos HTTP permitidos

⚠️ **Nota:** Configuração atual é permissiva para desenvolvimento. Para produção, especificar origens permitidas.

### Banco de Dados
- **Arquivo:** `coffeeshop.db`
- **Tipo:** SQLite
- **Tabelas:** `Chats`, `Messages`, `__EFMigrationsHistory`

## 📋 Tarefas de Build Disponíveis

1. **Build**: `dotnet build`
2. **Publish**: `dotnet publish`
3. **Watch**: `dotnet watch run` (desenvolvimento com hot-reload)

## 🎓 Principais Aprendizados

### ✅ Conceitos Dominados
- [x] Configuração básica do Semantic Kernel
- [x] Integração com Ollama
- [x] Estruturação de prompts de sistema
- [x] Configuração de projeto .NET 9
- [x] Injeção de dependências para IA
- [x] Configuração de Web API com Controllers
- [x] Swagger/OpenAPI para documentação
- [x] CORS para requisições cross-origin
- [x] Configuration Pattern com classes tipadas
- [x] Pipeline de middleware ASP.NET Core

### ✅ Funcionalidades Implementadas
- [x] Sistema de chat completo com Entity Framework
- [x] Banco de dados SQLite com migrações
- [x] Controller de mensagens com endpoints funcionais
- [x] Integração com Ollama para respostas da IA
- [x] Histórico de conversas persistente
- [x] Endpoints para consulta de mensagens
- [x] Tratamento de erros e null references
- [x] Relacionamento entre Chat e Messages
- [x] Auto-inicialização de chats

### 🔄 Em Desenvolvimento
- [ ] Sistema de múltiplos chats por usuário
- [ ] Autenticação e autorização
- [ ] Melhorias na interface de consulta
- [ ] Testes unitários e integração
- [ ] Logging estruturado

### 🎯 Próximos Passos
- [ ] Implementar sistema de usuários
- [ ] Adicionar paginação nas consultas
- [ ] Criar filtros avançados para mensagens
- [ ] Implementar cache de respostas
- [ ] Deploy em ambiente de produção
- [ ] Métricas e monitoramento

## 🐛 Problemas Encontrados e Soluções

### Problema 1: Configuração do API Settings
**Status:** ✅ Resolvido
**Descrição:** Variável `apiSettings` não definida no Program.cs
**Solução Implementada:**
- Criada classe `ApiSettings` em `Configuration/ApiSettings.cs`
- Configurado binding com `appsettings.json`
- Adicionado tratamento de null reference

### Problema 2: Entity Framework DbContextOptions
**Status:** ✅ Resolvido
**Descrição:** Erro de compilação - DbContextOptions não encontrado
**Solução Implementada:**
- Instalado pacote `Microsoft.EntityFrameworkCore.Sqlite`
- Configurado DbContext no Program.cs
- Adicionado connection string para SQLite

### Problema 3: Namespace e GUID Methods
**Status:** ✅ Resolvido
**Descrição:** Erros de compilação em Controllers/Mensagens.cs
**Solução Implementada:**
- Corrigido namespace `CoffeeShop.Controllers`
- Corrigido chamadas `Guid.NewGuid()` (era `Guid.New()`)
- Adicionadas todas as dependências necessárias

### Problema 4: Tabelas SQLite não criadas
**Status:** ✅ Resolvido
**Descrição:** Banco SQLite existia mas sem tabelas
**Solução Implementada:**
- Executado `dotnet ef migrations add InitialCreate`
- Executado `dotnet ef database update`
- Criadas tabelas `Chats` e `Messages` com relacionamento

### Problema 5: NullReferenceException no Chat
**Status:** ✅ Resolvido
**Descrição:** Runtime exception ao tentar enviar mensagem (_model era null)
**Solução Implementada:**
- Implementado inicialização automática no `OnInitializeAsync()`
- Adicionada verificação de segurança no método `Enviar()`
- Garantia que `_model` nunca seja null durante operações

### Problema 6: Foreign Key Constraint Failed
**Status:** ✅ Resolvido
**Descrição:** Erro SQLite ao salvar mensagens - chave estrangeira inválida
**Solução Implementada:**
- Anexar modelo ao contexto EF antes de criar mensagens
- Definir explicitamente propriedade `ChatModel` nas mensagens
- Recarregar modelo do contexto após criar novo chat

## 📖 Recursos de Estudo

### Documentação Oficial
- [Microsoft Semantic Kernel](https://learn.microsoft.com/en-us/semantic-kernel/)
- [Ollama Documentation](https://ollama.ai/)
- [ASP.NET Core](https://docs.microsoft.com/en-us/aspnet/core/)

### Tutoriais e Cursos
- **Balta.io** - Curso de Inteligência Artificial
- [Learn AI with Semantic Kernel](https://learn.microsoft.com/en-us/training/paths/get-started-semantic-kernel/)

## 💡 Insights e Anotações

### Padrões de Design Identificados
- **Dependency Injection** para gerenciamento do Kernel
- **Configuration Pattern** para settings da aplicação
- **Static Factory** para prompts do sistema

### Boas Práticas Observadas
- Separação de responsabilidades (Prompts em pasta específica)
- Configuração através de arquivos JSON
- Uso de tipos strongly-typed para configurações
- Pipeline de middleware bem estruturado
- Documentação automática da API
- Tratamento de null reference com operador ??

### Arquitetura de Middleware Pipeline
```csharp
// Ordem importante dos middlewares:
app.UseCors();           // 1. CORS primeiro
app.UseHttpsRedirection(); // 2. Redirecionamento HTTPS
app.UseAuthorization();   // 3. Autorização
app.MapControllers();     // 4. Roteamento para controllers
```

**Por que essa ordem?**
- **CORS** deve vir antes de qualquer processamento que possa precisar dos headers
- **HTTPS Redirect** garante conexões seguras
- **Authorization** verifica permissões antes do roteamento
- **MapControllers** processa as rotas finais

## 🔍 Debugging e Troubleshooting

### Comandos Úteis

#### Desenvolvimento .NET
```powershell
# Instalação do pacote Semantic Kernel Ollama (prerelease)
dotnet add package Microsoft.SemanticKernel.Connectors.Ollama --prerelease

# Instalação Entity Framework
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package Microsoft.EntityFrameworkCore.Design

# Build do projeto
dotnet build

# Executar em modo desenvolvimento
dotnet run

# Watch mode (hot-reload)
dotnet watch run

# Restore de pacotes
dotnet restore
```

#### Entity Framework Migrations
```powershell
# Criar nova migração
dotnet ef migrations add NomeDaMigracao

# Aplicar migrações ao banco
dotnet ef database update

# Listar migrações
dotnet ef migrations list

# Informações do contexto
dotnet ef dbcontext info

# Reverter migração
dotnet ef database update NomeMigracaoAnterior
```

#### Consultas SQLite
```powershell
# Via SQLite CLI (após download)
.\sqlite-tools-win32-x86-3430200\sqlite3.exe coffeeshop.db "SELECT * FROM Messages;"

# Com formatação
.\sqlite-tools-win32-x86-3430200\sqlite3.exe coffeeshop.db ".mode column" ".headers on" "SELECT * FROM Messages LIMIT 10;"

# Via API (aplicação rodando)
curl -X GET "http://localhost:5245/Mensagens/listar"

# Via navegador
http://localhost:5245/Mensagens/listar
http://localhost:5245/swagger
```

### Logs Importantes
- Verificar configuração do Ollama endpoint
- Monitorar resposta dos modelos de IA
- Acompanhar performance das chamadas

---

## 📝 Notas de Progresso

| Data | Atividade | Status |
|------|-----------|--------|
| 28/10/2025 | Criação do projeto base | ✅ |
| 28/10/2025 | Instalação do pacote Semantic Kernel Ollama | ✅ |
| 28/10/2025 | Criação da classe ApiSettings | ✅ |
| 28/10/2025 | Configuração Semantic Kernel | ✅ |
| 28/10/2025 | Implementação System Prompts | ✅ |
| 28/10/2025 | Configuração Web API + Controllers | ✅ |
| 28/10/2025 | Integração Swagger/OpenAPI | ✅ |
| 28/10/2025 | Configuração CORS | ✅ |
| 29/10/2025 | Instalação e configuração Entity Framework | ✅ |
| 29/10/2025 | Criação dos modelos Chat e ChatMessage | ✅ |
| 29/10/2025 | Implementação do AppDbContext | ✅ |
| 29/10/2025 | Criação e aplicação de migrações | ✅ |
| 29/10/2025 | Implementação Controller Mensagens completo | ✅ |
| 29/10/2025 | Correção de bugs e null references | ✅ |
| 29/10/2025 | Resolução de problemas de chave estrangeira | ✅ |
| 29/10/2025 | Implementação endpoints de consulta | ✅ |
| 29/10/2025 | Setup SQLite CLI para consultas diretas | ✅ |
| 29/10/2025 | Atualização completa da documentação | ✅ |

---

*Esta documentação será atualizada conforme o progresso do curso e desenvolvimento do projeto.*
