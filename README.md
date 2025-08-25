# ECommerceSystem - Plataforma de E-commerce Distribuída

## 📋 Visão Geral do Projeto
ECommerceSystem é uma plataforma de e-commerce distribuída construída com .NET 9.0, utilizando uma arquitetura de microsserviços moderna e escalável.

## 🏗️ Arquitetura do Sistema

### Diagrama de Arquitetura
```
┌─────────────────────────────────────────────────────────────┐
│                    CLIENTE / FRONTEND                       │
└─────────────────────────────┬───────────────────────────────┘
                              │
                              ▼
┌─────────────────────────────────────────────────────────────┐
│                    API GATEWAY (Ocelot)                    │
│                      Porta: 5000                           │
└─────────────────┬─────────────────────────┬─────────────────┘
                  │                         │
                  ▼                         ▼
┌─────────────────────────────────┐ ┌─────────────────────────────────┐
│        INVENTORY SERVICE        │ │          SALES SERVICE           │
│          Porta: 5001            │ │          Porta: 5002            │
│                                 │ │                                 │
│  ┌─────────────┐  ┌───────────┐ │ │  ┌─────────────┐  ┌───────────┐ │
│  │ Controllers │  │  Services  │ │ │  │ Controllers │  │  Services  │ │
│  └─────────────┘  └───────────┘ │ │  └─────────────┘  └───────────┘ │
│  ┌─────────────┐  ┌───────────┐ │ │  ┌─────────────┐  ┌───────────┐ │
│  │   Domain    │  │    DTOs   │ │ │  │   Domain    │  │    DTOs   │ │
│  └─────────────┘  └───────────┘ │ │  └─────────────┘  └───────────┘ │
│  ┌─────────────────────────────┐ │ │  ┌─────────────────────────────┐ │
│  │       Infrastructure        │ │ │  │       Infrastructure        │ │
│  └─────────────────────────────┘ │ │  └─────────────────────────────┘ │
└─────────────────┬─────────────────┘ └─────────────────┬─────────────────┘
                  │                                       │
                  ▼                                       ▼
┌─────────────────────────────────┐             ┌─────────────────────────────────┐
│        SQL SERVER               │             │           RABBITMQ              │
│      InventoryDb               │             │        (Mensageria)            │
└─────────────────────────────────┘             └─────────────────────────────────┘
```

### 📊 Fluxo de Comunicação entre Serviços
```
┌─────────────┐    HTTP    ┌─────────────┐    RabbitMQ    ┌─────────────┐
│   Cliente   │ ─────────► │ ApiGateway │ ─────────────► │ SalesService│
└─────────────┘            └─────────────┘               └─────────────┘
                                                              │
                                                              │ RabbitMQ
                                                              ▼
┌─────────────┐    HTTP    ┌─────────────┐               ┌─────────────┐
│   Cliente   │ ◄───────── │ ApiGateway │ ◄───────────── │InventoryService
└─────────────┘            └─────────────┘               └─────────────┘
```

## 🚀 Serviços do Sistema

### 1. 🔌 ApiGateway
- **Função**: Gateway de API centralizado usando Ocelot
- **Porta**: 5000
- **Responsabilidades**:
  - ✅ Roteamento inteligente de requisições
  - 🔐 Autenticação JWT centralizada
  - ⚡ Rate limiting e logging
  - 📊 Monitoramento de APIs

### 2. 📦 InventoryService
- **Função**: Gerenciamento completo de produtos e estoque
- **Porta**: 5001
- **Funcionalidades**:
  - ➕ Criar novos produtos
  - 👀 Visualizar produtos
  - ✏️ Atualizar informações
  - ❌ Excluir produtos
  - 📊 Controle de estoque em tempo real
  - 🔄 Sincronização via mensageria

### 3. 💳 SalesService
- **Função**: Processamento de pedidos e vendas
- **Porta**: 5002
- **Funcionalidades**:
  - 🛒 Criar novos pedidos
  - 📋 Listar pedidos existentes
  - 🔍 Detalhar pedidos específicos
  - 📈 Atualizar status de pedidos
  - 🗑️ Cancelar pedidos
  - 📤 Publicação de eventos de vendas

### 4. 🤝 Shared Library
- **Função**: Componentes compartilhados entre serviços
- **Conteúdo**:
  - 📋 DTOs (Objetos de Transferência de Dados)
  - 🎯 Eventos de domínio
  - 🔧 Entidades compartilhadas
  - ⚙️ Utilitários comuns

### 5. 🧪 Test Suite
- **Função**: Garantia de qualidade do código
- **Cobertura**:
  - ✅ Testes unitários
  - 🔗 Testes de integração
  - 🚀 Testes de performance

## 🛠️ Tecnologias Utilizadas

### 📋 Stack Tecnológica
```
┌─────────────────────────────────────────────────────────────┐
│                       .NET 9.0 Stack                        │
├─────────────────────────────────────────────────────────────┤
│  🎯 Entity Framework Core  │  🔐 JWT Authentication        │
│  📊 SQL Server            │  📡 RabbitMQ Messaging        │
│  🚀 Ocelot API Gateway    │  📝 Swagger/OpenAPI          │
│  🧪 xUnit Testing         │  📋 ASP.NET Core Web API     │
└─────────────────────────────────────────────────────────────┘
```

### 📊 Especificações Técnicas
| Tecnologia       | Versão    | Propósito                     |
|------------------|-----------|-------------------------------|
| .NET            | 9.0       | Framework principal           |
| Entity Framework| Core 9.0  | ORM e acesso a dados         |
| SQL Server      | 2019+     | Banco de dados relacional    |
| RabbitMQ        | 3.8+      | Mensageria assíncrona        |
| Ocelot          | 22.0.0+   | API Gateway                  |
| JWT             | System    | Autenticação e autorização   |
| Swagger         | 6.5.0+    | Documentação de APIs         |

## ⚙️ Configuração e Execução

### 📋 Pré-requisitos
- ✅ .NET 9.0 SDK
- ✅ SQL Server 2019 ou superior
- ✅ RabbitMQ 3.8 ou superior
- ✅ Git para controle de versão

### 🗄️ Configuração do Banco de Dados

**InventoryService** (appsettings.Development.json): 
```json
{
  "ConnectionStrings": {
    "InventoryDatabase": "Server=localhost\\SQLEXPRESS;Database=InventoryDb;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

**SalesService** (appsettings.Development.json): 
```json
{
  "ConnectionStrings": {
    "SalesDatabase": "Server=localhost\\SQLEXPRESS;Database=SalesDb;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

**Configuração de Produção** (appsettings.Production.json):
```json
{
  "ConnectionStrings": {
    "InventoryDatabase": "Server=${DB_SERVER};Database=${DB_NAME:-InventoryDb};User Id=${DB_USER};Password=${DB_PASSWORD};TrustServerCertificate=${DB_TRUST_CERT:-false};Encrypt=${DB_ENCRYPT:-true};"
  }
}
```

### 📨 Configuração do RabbitMQ
```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "UserName": "guest",
    "Password": "guest",
    "ExchangeName": "ecommerce_exchange",
    "RoutingKey": "sale.confirmed",
    "QueueName": "inventory_queue"
  }
}
```

### 🚀 Execução dos Serviços

**ApiGateway**:
```bash
cd ApiGateway
dotnet run
```

**InventoryService**:
```bash
cd InventoryService
dotnet ef database update  # Aplicar migrações
dotnet run
```

**SalesService**:
```bash
cd SalesService
dotnet ef database update  # Aplicar migrações
dotnet run
```

## 📡 Endpoints da API

### 📦 InventoryService (Porta 5001)
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/product` | Listar todos os produtos |
| GET | `/api/product/{id}` | Obter produto por ID |
| POST | `/api/product` | Criar novo produto |
| PUT | `/api/product/{id}` | Atualizar produto |
| DELETE | `/api/product/{id}` | Excluir produto |
| GET | `/api/product/{id}/stock` | Verificar estoque |
| POST | `/api/product/{id}/reduce-stock` | Reduzir estoque |

### 💳 SalesService (Porta 5002)
| Método | Endpoint | Descrição |
|--------|----------|-----------|
| GET | `/api/order` | Listar todos os pedidos |
| GET | `/api/order/{id}` | Obter pedido por ID |
| POST | `/api/order` | Criar novo pedido |
| PUT | `/api/order/{id}/status` | Atualizar status |
| DELETE | `/api/order/{id}` | Excluir pedido |

### 🔌 ApiGateway (Porta 5000)
| Rota | Destino | Descrição |
|------|---------|-----------|
| `/api/inventory/*` | InventoryService | Roteia para serviço de inventário |
| `/api/sales/*` | SalesService | Roteia para serviço de vendas |

## 🔄 Fluxo de Venda Completo

### 📊 Diagrama de Sequência
```
┌─────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐    ┌─────────────┐
│ Cliente │    │ ApiGateway  │    │SalesService │    │  RabbitMQ   │    │InventorySvc │
└─────────┘    └─────────────┘    └─────────────┘    └─────────────┘    └─────────────┘
    │               │               │               │               │
    │─POST /order──►│               │               │               │
    │               │─POST /order──►│               │               │
    │               │               │─Valida estoque│               │
    │               │               │─Cria pedido───│               │
    │               │               │─Publica evento│               │
    │               │               │───────────────►│               │
    │               │               │               │─Distribui msg─►│
    │               │               │               │               │─Consome evento│
    │               │               │               │               │─Atualiza estoque│
    │               │               │◄─Confirmação──│               │
    │               │◄─201 Created──│               │               │
    │◄─201 Created──│               │               │               │
```

### 📝 Passo a Passo do Fluxo
1. **🎯 Cliente solicita pedido** via SalesService através do ApiGateway
2. **✅ Validação de estoque** é realizada consultando o InventoryService via HTTP
3. **📦 Pedido é criado** no SalesService com status "Processando"
4. **📤 Evento de venda confirmada** é publicado no RabbitMQ (exchange: ecommerce_exchange, routing key: sale.confirmed)
5. **📥 InventoryService consome o evento** da fila "inventory_queue" e atualiza o estoque
6. **🔄 Status do pedido** é atualizado para "Concluído"
7. **📋 Cliente recebe confirmação** da operação

## 🔐 Sistema de Autenticação

### 📋 Esquema JWT
```
┌─────────────────────────────────────────────────────────────┐
│                       JWT Authentication                    │
├─────────────────────────────────────────────────────────────┤
│  Header: { "alg": "HS256", "typ": "JWT" }                  │
│  Payload: { "sub": "user123", "name": "João Silva", ... }  │
│  Signature: HMACSHA256(base64UrlEncode(header) + "." +     │
│             base64UrlEncode(payload), secret)              │
└─────────────────────────────────────────────────────────────┘
```

### ⚙️ Configuração JWT
```json
{
  "JwtSettings": {
    "SecretKey": "your_secret_key",
    "Issuer": "your_issuer", 
    "Audience": "your_audience"
  }
}
```

### 📝 Uso do Token
```http
GET /api/order HTTP/1.1
Host: localhost:5000
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json
```

## 🧪 Testes e Qualidade

### 📊 Estratégia de Testes
```
┌─────────────────────────────────────────────────────────────┐
│                   Test Pyramid Strategy                     │
├─────────────────────────────────────────────────────────────┤
│  🔺 20% - Testes End-to-End (Integração)                   │
│  🔺 30% - Testes de Integração (Serviços)                  │
│  🔺 50% - Testes Unitários (Lógica de Negócio)             │
└─────────────────────────────────────────────────────────────┘
```

### 🚀 Execução de Testes
```bash
# Executar todos os testes
cd Tests
dotnet test

# Executar testes com cobertura
dotnet test --collect:"XPlat Code Coverage"

# Executar testes específicos
dotnet test --filter "Category=Unit"
```

## 🏗️ Estrutura de Desenvolvimento

### 📁 Organização de Pastas por Serviço
```
Service/
├── Controllers/          # 🎯 Endpoints da API
├── Services/             # ⚙️ Lógica de negócio
├── Domain/              # 🏢 Entidades de domínio
├── Infrastructure/      # 🗄️ Acesso a dados (DbContext, Migrations)
├── DTOs/               # 📋 Objetos de transferência
├── Properties/          # ⚙️ Configurações
└── appsettings.json     # ⚙️ Configurações de ambiente
```

### 🔧 Configuração de Banco de Dados
- **Entity Framework Core**: ORM para acesso a dados
- **Migrations**: Gerenciamento de schema do banco
- **DbInitializers**: População inicial de dados
- **Connection Strings**: Configuradas em appsettings.json

### 🔄 Próximas Melhorias
- [ ] ✅ Implementar mais testes de integração
- [ ] 📊 Adicionar monitoramento com Application Insights
- [ ] 🚀 Configurar CI/CD com GitHub Actions
- [ ] 🐳 Dockerizar aplicação e serviços
- [ ] 🔄 Implementar cache com Redis
- [ ] 📈 Adicionar métricas de performance
- [ ] 🔒 Melhorar segurança com rate limiting
- [ ] 🌐 Implementar internacionalização

## 🤝 Contribuição

### 📋 Processo de Contribuição
1. **Fork** do projeto
2. **Branch** para feature (`git checkout -b feature/nova-funcionalidade`)
3. **Commit** das mudanças (`git commit -m 'Adiciona nova funcionalidade'`)
4. **Push** para a branch (`git push origin feature/nova-funcionalidade`)
5. **Pull Request** para revisão

### 📝 Guidelines de Código
- ✅ Seguir convenções do .NET
- ✅ Usar nomes descritivos em inglês
- ✅ Documentar métodos públicos
- ✅ Manter cobertura de testes > 80%
- ✅ Validar inputs e tratar exceções

## 📄 Licença
Este projeto está sob a licença MIT. Veja o arquivo `LICENSE` para mais detalhes.

---

**Desenvolvido com ❤️ usando .NET 9.0 e Arquitetura de Microsserviços**
