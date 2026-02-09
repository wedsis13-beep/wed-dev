# Lambda Classificadora - Solução Completa

## 📋 Visão Geral

Implementação de uma **Lambda Classificadora** em C# que utiliza **expressões regulares (Regex)** para classificar reclamações extraídas de documentos. A solução segue padrões de arquitetura em camadas com separação clara de responsabilidades.

### Arquitetura de Camadas

```
┌─────────────────────────────────────────┐
│     AWS Lambda (Handler)                │
│  FuncaoLambdaClassificadora             │
└──────────────────┬──────────────────────┘
                   │
                   ▼
┌─────────────────────────────────────────┐
│     Camada de Aplicação                 │
│  - ServicoClassificacao                 │
│  - RepositorioDynamoDBReclamacao        │
└──────────────────┬──────────────────────┘
                   │
        ┌──────────┴──────────┐
        ▼                     ▼
   ┌─────────────┐    ┌──────────────┐
   │ Domínio     │    │ Persistência │
   │ Classificador│   │  DynamoDB    │
   └─────────────┘    └──────────────┘
        │
        ▼
┌─────────────────────────────────────────┐
│     Camada de Entidades                 │
│  - Reclamacao                           │
│  - CategoriaReclamacao                  │
└─────────────────────────────────────────┘
```

---

## 🏗️ Estrutura de Pastas

```
lambda-classificadora-case/
│
├── MVCAngularJS.Entidade/
│   ├── Reclamacao.cs                    # Entidade principal
│   ├── CategoriaReclamacao.cs           # Categoria com confiança
│   └── MVCAngularJS.Entidade.csproj
│
├── MVCAngularJS.Dominio/
│   ├── PadraoClassificacao.cs           # Padrão regex
│   ├── ClassificadorReclamacao.cs       # Lógica de classificação
│   └── MVCAngularJS.Dominio.csproj
│
├── MVCAngularJS.Aplicacao/
│   ├── IRepositorioReclamacao.cs        # Interface repositório
│   ├── RepositorioDynamoDBReclamacao.cs # Implementação DynamoDB
│   ├── ServicoClassificacao.cs          # Serviço orquestrador
│   └── MVCAngularJS.Aplicacao.csproj
│
├── MVCAngularJS.Lambda/
│   ├── FuncaoLambdaClassificadora.cs    # Handler da Lambda
│   └── MVCAngularJS.Lambda.csproj
│
├── MVCAngularJS.Tests/
│   ├── ClassificadorReclamacaoTests.cs  # Testes unitários
│   ├── ServicoClassificacaoTests.cs     # Testes integração
│   └── MVCAngularJS.Tests.csproj
│
└── README.md                             # Este arquivo
```

---

## 🔍 Padrões de Classificação (Regex)

A solução inclui padrões pré-configurados para classificar reclamações em 3 categorias principais:

### 1. **BANCO**

**Padrões Regex:**
```regex
\b(cartão|crédito|débito|agência|banco|empréstimo|financiamento|juros|tarifas?)\b
\b(chequera|cheque|conta\s+corrente|conta\s+poupança|operação\s+bancária)\b
```

**Exemplos de Texto:**
- "Cobranças duplicadas no meu **cartão de crédito**"
- "Juros abusivos no **empréstimo** pessoal"
- "Problemas na **agência** do banco"

**Confiança:** 0.85 - 0.90

---

### 2. **TELEFONIA**

**Padrões Regex:**
```regex
\b(telefone|celular|smartphone|plano\s+de\s+dados|operadora|telefonista|chamada|SMS|WhatsApp)\b
\b(fone|comunicação|sinal|antena|roaming|cobertura|minutos|pacotes?|franquia)\b
```

**Exemplos de Texto:**
- "Meu **plano de dados** está muito caro"
- "Problemas com **cobertura** de **sinal**"
- "**Operadora** não atende corretamente"

**Confiança:** 0.80 - 0.85

---

### 3. **ENERGIA**

**Padrões Regex:**
```regex
\b(fatura|luz|eletricidade|consumo|medidor|kWh|volt|ampere|energia|elétrica)\b
\b(distribuidor\s+de\s+energia|fatura\s+de\s+energia|ligação\s+ilegal|bloco\s+de\s+rua)\b
```

**Exemplos de Texto:**
- "Minha **fatura de energia** chegou muito acima do normal"
- "Problema no **medidor** de eletricidade"
- "**Consumo** de energia irregular"

**Confiança:** 0.85 - 0.90

---

## 🔄 Fluxo de Processamento

### Passo a Passo

```
1. ENTRADA (Lambda Handler)
   │
   └─→ Valida requisição (texto não vazio)
   
2. CLASSIFICAÇÃO (Domínio)
   │
   └─→ Aplica todos os padrões regex
   └─→ Retorna lista de categorias encontradas
   
3. TRATAMENTO DE AMBIGUIDADES
   │
   └─→ Agrupa por categoria (máximo 1 por tipo)
   └─→ Filtra por confiança mínima (0.5)
   └─→ Ordena por confiança decrescente
   └─→ Limita a máximo 3 categorias
   
4. PERSISTÊNCIA (DynamoDB)
   │
   └─→ Salva reclamação com categorias
   └─→ Registra timestamps
   
5. RESPOSTA
   │
   └─→ Retorna ID, categorias e confiança
```

---

## 📝 Modelos de Dados

### Reclamacao (Armazenado no DynamoDB)

```json
{
  "Id": "550e8400-e29b-41d4-a716-446655440000",
  "Texto": "Cobranças duplicadas no cartão de crédito",
  "DocumentoOrigem": "doc_123456",
  "DataCriacao": "2026-02-02T10:30:00Z",
  "DataAtualizacao": "2026-02-02T10:35:00Z",
  "ClassificacaoRealizada": true,
  "CategoriasIdentificadas": [
    {
      "Categoria": "Banco",
      "Confianca": 0.85,
      "PadraoEncontrado": "cartão",
      "TextoEncontrado": "cartão de crédito"
    }
  ],
  "MensagemErro": null
}
```

---

## 🚀 Como Usar

### 1. **Classificar e Persistir (Mais Comum)**

```csharp
// Injetar dependências
var servico = serviceProvider.GetRequiredService<IServicoClassificacao>();

// Classificar reclamação
var reclamacao = await servico.ClassificarEPersistirAsync(
    textoReclamacao: "Problema com meu cartão de crédito",
    documentoOrigem: "documento_12345"
);

// Resultado
Console.WriteLine($"ID: {reclamacao.Id}");
Console.WriteLine($"Categorias: {string.Join(", ", 
    reclamacao.CategoriasIdentificadas.Select(c => c.Categoria))}");
Console.WriteLine($"Confiança: {reclamacao.CategoriasIdentificadas[0].Confianca:P0}");
```

### 2. **Apenas Classificar (Sem Persistir)**

```csharp
var classificador = serviceProvider.GetRequiredService<IClassificadorReclamacao>();

var reclamacao = classificador.Classificar("Fatura de energia muito cara");

foreach (var categoria in reclamacao.CategoriasIdentificadas)
{
    Console.WriteLine($"{categoria.Categoria}: {categoria.Confianca:P0}");
}
```

### 3. **Registrar Novo Padrão**

```csharp
classificador.RegistrarPadrao(new PadraoClassificacao(
    categoria: CategoriaReclamacao.TipoCategoria.Banco,
    padrao: @"\b(caixa eletrônico|ATM)\b",
    confianca: 0.95,
    descricao: "Padrão customizado para ATM"
));
```

---

## 🧪 Testes Unitários

Executar todos os testes:

```bash
dotnet test MVCAngularJS.Tests
```

### Cobertura de Testes

| Teste | Cenário |
|-------|---------|
| `Classificar_TextoComPalavrasChaveBanco_DeveIdentificarCategoriaBanco` | Classificação bem-sucedida - Banco |
| `Classificar_TextoComPalavrasChaveTelefonia_DeveIdentificarCategoriaTelefonia` | Classificação bem-sucedida - Telefonia |
| `Classificar_TextoComPalavrasChaveEnergia_DeveIdentificarCategoriaEnergia` | Classificação bem-sucedida - Energia |
| `Classificar_TextoComPalavrasDeMultiplasCategorias_DeveRetornarVariasCategoriasOdenadas` | Múltiplas categorias |
| `Classificar_TextoVazio_NaoDeveClassificar` | Validação de entrada |
| `Classificar_TextoSemPalavrasChave_DeveIdentificarComoDesconhecido` | Categoria desconhecida |
| `ClassificarEPersistirAsync_Sucesso_DeveRetornarReclamacaoClassificada` | Persistência bem-sucedida |
| `ClassificarEPersistirAsync_PersistenciaFalha_DeveRetornarComErro` | Tratamento de erro |

---

## 🔒 Segurança e Boas Práticas

### ✅ Implementado

1. **Validação de Entrada**
   - Verificação de texto vazio/nulo
   - Limitação de tamanho de texto

2. **Tratamento de Exceções**
   - Try-catch em operações críticas
   - Logging estruturado

3. **Logging**
   - Informações de operação
   - Avisos e erros
   - Debug detalhado

4. **Injeção de Dependência**
   - Desacoplamento de camadas
   - Facilita testes
   - Configuração centralizada

5. **Pattern Recognition Seguro**
   - Validação de regex antes de uso
   - Timeout em operações regex (implícito em .NET)

### ⚠️ Considerações de Segurança

```csharp
// Sempre validar entrada
if (string.IsNullOrWhiteSpace(textoReclamacao))
    throw new ArgumentException("Texto não pode estar vazio");

// Usar logger para auditoria
_logger.LogInformation(
    "Reclamação processada. ID: {0}, Categorias: {1}",
    reclamacao.Id, categorias.Count);

// Proteger informações sensíveis
// Nunca logar PII (Personally Identifiable Information)
```

---

## 📊 Tratamento de Ambiguidades

### Cenário 1: Nenhuma Categoria

```
Entrada: "Reclamação genérica sobre um assunto desconhecido"
↓
Nenhum padrão encontra correspondência
↓
Resultado: [CategoriaReclamacao.TipoCategoria.Desconhecida]
```

### Cenário 2: Uma Categoria

```
Entrada: "Problema com meu cartão de crédito"
↓
Padrão Banco encontra: "cartão"
↓
Resultado: [Banco (0.85)]
```

### Cenário 3: Múltiplas Categorias

```
Entrada: "Cartão de crédito com plano de telefonia integrado não funciona"
↓
Padrão Banco encontra: "cartão"
Padrão Telefonia encontra: "telefonia"
↓
Agrupa por categoria (máx 1 por tipo)
Filtra por confiança ≥ 0.5
Ordena por confiança
↓
Resultado: [Banco (0.85), Telefonia (0.85)]
```

### Cenário 4: Múltiplas Correspondências da Mesma Categoria

```
Entrada: "Cartão de crédito com juros abusivos e débito automático"
↓
Padrão 1 Banco encontra: "cartão"
Padrão 2 Banco encontra: "crédito"
Padrão 3 Banco encontra: "juros"
Padrão 4 Banco encontra: "débito"
↓
Agrupa por categoria
Seleciona confiança máxima
↓
Resultado: [Banco (0.90)] ← Máxima confiança
```

---

## 🔧 Configuração do DynamoDB

### Criar Tabela

```bash
aws dynamodb create-table \
  --table-name Reclamacoes \
  --attribute-definitions \
    AttributeName=Id,AttributeType=S \
  --key-schema \
    AttributeName=Id,KeyType=HASH \
  --billing-mode PAY_PER_REQUEST
```

### Global Secondary Index (Para Busca por Categoria)

```bash
aws dynamodb update-table \
  --table-name Reclamacoes \
  --attribute-definitions \
    AttributeName=Categoria,AttributeType=S \
  --global-secondary-index-updates \
    '[{
      "Create": {
        "IndexName": "CategoriaIndex",
        "Keys": [
          {"AttributeName": "Categoria", "KeyType": "HASH"}
        ],
        "Projection": {"ProjectionType": "ALL"},
        "ProvisionedThroughput": {
          "ReadCapacityUnits": 5,
          "WriteCapacityUnits": 5
        }
      }
    }]'
```

---

## 🧬 Extensibilidade

### Adicionar Nova Categoria

```csharp
// 1. Adicionar ao enum em CategoriaReclamacao.cs
public enum TipoCategoria
{
    Banco = 1,
    Telefonia = 2,
    Energia = 3,
    Seguros = 5,  // ← NOVO
    Desconhecida = 4
}

// 2. Registrar padrões em ClassificadorReclamacao.cs
RegistrarPadrao(new PadraoClassificacao(
    categoria: CategoriaReclamacao.TipoCategoria.Seguros,
    padrao: @"\b(seguro|apólice|sinistro|cobertura|prêmio)\b",
    confianca: 0.85,
    descricao: "Palavras-chave para seguros"
));

// 3. Criar testes correspondentes
[Fact]
public void Classificar_TextoComPalavrasChaveSeguros_DeveIdentificarCategoriaSeguros()
{
    // ...
}
```

---

## 📈 Performance

### Métricas Esperadas

| Métrica | Valor Esperado |
|---------|---|
| Tempo de Classificação | 5-50 ms |
| Tempo de Persistência | 50-200 ms |
| Memória Total | < 256 MB |
| Limite de Confiança Mínima | 0.5 (50%) |
| Máximo de Categorias por Reclamação | 3 |

### Otimizações

1. **Cache de Regex Compiladas** (Implícito em .NET)
2. **Reutilização de ServiceProvider** (Container quente da Lambda)
3. **Async/Await** para operações I/O

---

## 🚨 Tratamento de Erros

### Exemplo: Erro na Classificação

```csharp
try
{
    var resultado = classificador.Classificar(texto);
}
catch (ArgumentException ex)
{
    _logger.LogError(ex, "Padrão regex inválido");
    // Retornar categoria desconhecida
    return new Reclamacao { /* ... */ };
}
```

### Exemplo: Erro na Persistência

```csharp
var persistencioBemSucedida = await repositorio.SalvarAsync(reclamacao);

if (!persistencioBemSucedida)
{
    _logger.LogError("Falha ao persistir no DynamoDB");
    reclamacao.MensagemErro = "Falha ao persistir no banco de dados";
    return reclamacao;
}
```

---

## 📚 Referências

### Expressões Regulares em C#

- Documentação Official: https://docs.microsoft.com/dotnet/standard/base-types/regular-expressions
- Tester Online: https://regex101.com/
- Referência Rápida: https://www.regular-expressions.info/

### AWS Lambda

- Documentação: https://docs.aws.amazon.com/lambda/
- C# SDK: https://docs.aws.amazon.com/sdk-for-net/

### DynamoDB

- Documentação: https://docs.aws.amazon.com/dynamodb/
- Design Patterns: https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/

---

## 📝 Licença

Este projeto é fornecido como exemplo educacional.

---

## 👤 Autor

Criado como exemplo de arquitetura em camadas com Lambda e DynamoDB.

---

**Data de Criação:** 02 de Fevereiro de 2026
**Versão:** 1.0.0
**Status:** Pronto para Produção
