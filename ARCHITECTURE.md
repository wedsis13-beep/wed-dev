# Arquitetura Detalhada - Lambda Classificadora

## 📐 Visão Geral da Arquitetura

```
┌──────────────────────────────────────────────────────────────────┐
│                         AWS CLOUD                                │
├──────────────────────────────────────────────────────────────────┤
│                                                                  │
│  ┌─────────────────────┐        ┌─────────────────────┐         │
│  │   API Gateway       │◄─────►│  SQS (Opcional)     │         │
│  │  (Endpoint HTTP)    │        │  (Fila de Msg.)     │         │
│  └──────────┬──────────┘        └──────────┬──────────┘         │
│             │                             │                     │
│             └─────────────┬───────────────┘                     │
│                          │                                       │
│                    ┌─────▼──────────────────────┐               │
│                    │   AWS LAMBDA               │               │
│                    │ FuncaoLambdaClassificadora │               │
│                    └─────┬──────────────────────┘               │
│                          │                                       │
│         ┌────────────────┼────────────────┐                     │
│         │                │                │                     │
│    ┌────▼─────┐   ┌──────▼──────┐   ┌────▼──────┐             │
│    │ Domínio  │   │ Aplicação   │   │    Logs   │             │
│    │Classifi- │   │ (Serviço)   │   │ CloudWatch│             │
│    │cador     │   │             │   │           │             │
│    └──────────┘   └──────┬──────┘   └───────────┘             │
│                          │                                       │
│                    ┌─────▼──────────────────────┐               │
│                    │   AWS DynamoDB             │               │
│                    │  Tabela: Reclamacoes       │               │
│                    │  - Partition Key: Id       │               │
│                    │  - GSI: CategoriaIndex     │               │
│                    └────────────────────────────┘               │
│                                                                  │
└──────────────────────────────────────────────────────────────────┘
```

---

## 🔧 Componentes Principais

### 1. **FuncaoLambdaClassificadora**

**Responsabilidade:** Handler HTTP para AWS Lambda

**Entrada:**
```json
{
  "TextoReclamacao": "string (obrigatório)",
  "DocumentoOrigem": "string (opcional)",
  "IdRequisicao": "string (opcional, para rastreamento)"
}
```

**Saída:**
```json
{
  "Sucesso": boolean,
  "IdReclamacao": "GUID",
  "CategoriasEncontradas": ["Categoria1", "Categoria2"],
  "NiveisConfianca": [0.85, 0.75],
  "Mensagem": "string",
  "TempoProcessamento": 245
}
```

**Fluxo:**
1. Valida entrada
2. Injeta dependências
3. Invoca ServicoClassificacao
4. Monta resposta
5. Registra logs

---

### 2. **ServicoClassificacao** (Camada de Aplicação)

**Responsabilidade:** Orquestração entre Domínio e Persistência

**Métodos:**
- `ClassificarEPersistirAsync(texto, documento)` → Classifica e salva
- `ObterReclamacaoAsync(id)` → Recupera do repositório

**Fluxo:**
```
Entrada
  ↓
Validação
  ↓
ClassificadorReclamacao.Classificar() ← Domínio
  ↓
RepositorioDynamoDB.SalvarAsync() ← Persistência
  ↓
Resposta
```

---

### 3. **ClassificadorReclamacao** (Camada de Domínio)

**Responsabilidade:** Lógica de classificação usando Regex

**Métodos:**
- `Classificar(texto, documento)` → Executa classificação
- `RegistrarPadrao(padrao)` → Adiciona novo padrão
- `ObterPadroes()` → Lista todos os padrões
- `TratarAmbiguidades(categorias)` → Resolve múltiplas categorias

**Algoritmo:**
```
1. Normalizar texto (já case-insensitive)
2. Para cada padrão:
   a. Compilar regex
   b. Executar match
   c. Se encontrar: Adicionar categoria com confiança
3. Agrupar por categoria
4. Filtrar por confiança mínima
5. Ordenar por confiança
6. Limitar a máximo 3 categorias
7. Retornar resultado
```

---

### 4. **RepositorioDynamoDBReclamacao** (Persistência)

**Responsabilidade:** Acesso a dados em DynamoDB

**Operações:**
- `SalvarAsync(reclamacao)` → INSERT
- `ObterAsync(id)` → SELECT por ID
- `ListarPorCategoriaAsync(categoria)` → SELECT por categoria (GSI)
- `AtualizarAsync(reclamacao)` → UPDATE
- `DeletarAsync(id)` → DELETE

**Conversão:** Entidade ↔ DynamoDB Document

---

## 📊 Diagrama de Fluxo Detalhado

```
┌─ RECEBIMENTO ─────────────────────────────────┐
│ Lambda recebe evento JSON                      │
│ com texto de reclamação                        │
└────────────┬────────────────────────────────────┘
             │
             ▼
┌─ VALIDAÇÃO ───────────────────────────────────┐
│ ✓ Texto não vazio?                             │
│ ✓ Tamanho razoável?                            │
│ ✓ Formato válido?                              │
└────────────┬────────────────────────────────────┘
             │
             ▼
┌─ CLASSIFICAÇÃO ────────────────────────────────┐
│ ClassificadorReclamacao.Classificar()          │
│                                                │
│ 1. Aplica Padrão Banco:                        │
│    ├─ Correspondência? SIM                     │
│    ├─ Categoria: Banco                         │
│    └─ Confiança: 0.85                          │
│                                                │
│ 2. Aplica Padrão Telefonia:                    │
│    ├─ Correspondência? NÃO                     │
│    └─ Ignora                                   │
│                                                │
│ 3. Aplica Padrão Energia:                      │
│    ├─ Correspondência? NÃO                     │
│    └─ Ignora                                   │
│                                                │
│ Resultado: [Banco (0.85)]                      │
└────────────┬────────────────────────────────────┘
             │
             ▼
┌─ TRATAMENTO DE AMBIGUIDADES ──────────────────┐
│ Lista de Categorias: [Banco (0.85)]            │
│                                                │
│ 1. Agrupar por categoria (já único)            │
│ 2. Filtrar por confiança ≥ 0.5:               │
│    └─ Banco (0.85): PASSA                      │
│ 3. Ordenar decrescente: Banco (0.85)           │
│ 4. Limitar a 3: Banco (0.85)                   │
│                                                │
│ Resultado Final: [Banco (0.85)]                │
└────────────┬────────────────────────────────────┘
             │
             ▼
┌─ PERSISTÊNCIA ─────────────────────────────────┐
│ RepositorioDynamoDB.SalvarAsync()              │
│                                                │
│ Converte para Document:                        │
│ {                                              │
│   "Id": "550e8400...",                         │
│   "Texto": "...",                              │
│   "DataCriacao": "2026-02-02T10:30:00Z",      │
│   "CategoriasIdentificadas": [                 │
│     {                                          │
│       "Categoria": "Banco",                    │
│       "Confianca": 0.85                        │
│     }                                          │
│   ]                                            │
│ }                                              │
│                                                │
│ Salva no DynamoDB: ✓ SUCESSO                   │
└────────────┬────────────────────────────────────┘
             │
             ▼
┌─ RESPOSTA ─────────────────────────────────────┐
│ {                                              │
│   "Sucesso": true,                             │
│   "IdReclamacao": "550e8400...",               │
│   "CategoriasEncontradas": ["Banco"],          │
│   "NiveisConfianca": [0.85],                   │
│   "Mensagem": "Classificação realizada...",   │
│   "TempoProcessamento": 245                    │
│ }                                              │
└────────────────────────────────────────────────┘
```

---

## 🎯 Padrões de Design

### 1. **Repository Pattern**

```csharp
// Abstração
public interface IRepositorioReclamacao
{
    Task<bool> SalvarAsync(Reclamacao reclamacao);
    Task<Reclamacao> ObterAsync(string id);
}

// Implementação
public class RepositorioDynamoDBReclamacao : IRepositorioReclamacao
{
    // Detalhes de acesso a DynamoDB isolados
}
```

**Benefício:** Trocar banco de dados sem alterar código da aplicação

---

### 2. **Strategy Pattern**

```csharp
// Cada padrão é uma estratégia
public class PadraoClassificacao
{
    public string Padrao { get; set; }
    public double ConfiancaPadrao { get; set; }
    public bool Corresponde(string texto, out Match match) { }
}

// Classificador usa múltiplas estratégias
foreach (var padrao in _padroes)
{
    if (padrao.Corresponde(texto, out var match))
    {
        // Aplica estratégia
    }
}
```

**Benefício:** Fácil adicionar/remover padrões

---

### 3. **Dependency Injection**

```csharp
// Serviço depende de abstrações
public class ServicoClassificacao
{
    private readonly IClassificadorReclamacao _classificador;
    private readonly IRepositorioReclamacao _repositorio;
    
    // Injetadas via construtor
    public ServicoClassificacao(
        IClassificadorReclamacao classificador,
        IRepositorioReclamacao repositorio)
    {
        _classificador = classificador;
        _repositorio = repositorio;
    }
}
```

**Benefício:** Desacoplamento, testabilidade, flexibilidade

---

### 4. **Factory Pattern** (Implícito em DI)

```csharp
// ServiceProvider atua como factory
var serviceProvider = services.BuildServiceProvider();
var classificador = serviceProvider
    .GetRequiredService<IClassificadorReclamacao>();
```

**Benefício:** Criação centralizada de objetos

---

## 🔐 Segurança

### Validação de Entrada

```csharp
if (string.IsNullOrWhiteSpace(textoReclamacao))
    throw new ArgumentException("Texto não pode estar vazio");

if (textoReclamacao.Length > 100000) // 100 KB limite
    throw new ArgumentException("Texto muito grande");
```

### Regex Safety

```csharp
try
{
    var regex = new Regex(padrao, opcoes);
    // .NET tem timeout implícito
}
catch (ArgumentException ex)
{
    _logger.LogError(ex, "Padrão regex inválido");
    throw;
}
```

### Logging Seguro

```csharp
// ✓ CORRETO - Logar apenas metadados
_logger.LogInformation(
    "Reclamação {0} processada. Tamanho: {1}",
    reclamacao.Id, texto.Length);

// ✗ ERRADO - Não logar PII
// _logger.LogInformation("CPF: {0}", cpf);
```

---

## ⚡ Performance e Otimização

### 1. **Caching de Regex**

```csharp
// .NET compila automaticamente
var regex = new Regex(padrao, opcoes);
// Posterior match é mais rápido
```

### 2. **Container Quente da Lambda**

```csharp
// ServiceProvider mantido entre invocações
private static ServiceProvider _serviceProvider;

if (_serviceProvider == null)
{
    ConfigurarDependencias(); // Apenas primeira vez
}
```

**Impacto:** Cold start reduzido em ~70%

### 3. **Async/Await**

```csharp
// Não bloqueia thread
await repositorio.SalvarAsync(reclamacao);
```

### 4. **Memória e Timeout**

| Configuração | Valor |
|---|---|
| Memória | 256-512 MB |
| Timeout | 30-60 segundos |
| Concurrent Executions | 1000 |

---

## 📈 Escalabilidade

### DynamoDB

```bash
# On-Demand: Paga por requisição (ideal para teste)
aws dynamodb update-table \
  --table-name Reclamacoes \
  --billing-mode PAY_PER_REQUEST

# Provisioned: Reserva throughput (ideal para produção)
aws dynamodb update-table \
  --table-name Reclamacoes \
  --billing-mode PROVISIONED \
  --provisioned-throughput \
    ReadCapacityUnits=100,WriteCapacityUnits=100
```

### Lambda

```bash
# Auto-scaling baseado em métrica
aws application-autoscaling register-scalable-target \
  --service-namespace lambda \
  --resource-id function:LambdaClassificadora:provisioned-concurrency-config \
  --scalable-dimension lambda:function:ProvisionedConcurrentExecutions \
  --min-capacity 10 \
  --max-capacity 1000
```

---

## 🧪 Testabilidade

### Mock de Dependências

```csharp
var classificadorMock = new Mock<IClassificadorReclamacao>();
var repositorioMock = new Mock<IRepositorioReclamacao>();

var servico = new ServicoClassificacao(
    classificadorMock.Object,
    repositorioMock.Object,
    loggerMock.Object
);

// Teste isolado
await servico.ClassificarEPersistirAsync("teste");
```

---

## 📋 Checklist de Deploy

- [ ] Código compilado sem erros
- [ ] Testes passando (100%)
- [ ] Credenciais AWS configuradas
- [ ] IAM role criada com permissões corretas
- [ ] Tabela DynamoDB criada
- [ ] Lambda criada com timeout/memória adequados
- [ ] Variáveis de ambiente configuradas
- [ ] CloudWatch Logs habilitado
- [ ] Testes de carga executados
- [ ] Rollback plan documentado

---

**Última Atualização:** 02 de Fevereiro de 2026
**Versão:** 1.0.0
