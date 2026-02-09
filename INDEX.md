# 📑 Índice Completo - Lambda Classificadora

## 🎯 Comece Aqui

### Para Iniciantes
1. Leia [README.md](README.md) - Visão geral e exemplos de uso
2. Explore [MVCAngularJS.Exemplo/ExemploDeUso.cs](MVCAngularJS.Exemplo/ExemploDeUso.cs) - Exemplos práticos
3. Consulte [SUMMARY.md](SUMMARY.md) - Sumário do que foi criado

### Para Arquitetos
1. Leia [ARCHITECTURE.md](ARCHITECTURE.md) - Arquitetura detalhada
2. Analise componentes em [MVCAngularJS.Dominio/](MVCAngularJS.Dominio/)
3. Verifique padrões de design implementados

### Para DevOps
1. Consulte [DEPLOYMENT.md](DEPLOYMENT.md) - Guia de deploy
2. Verifique scripts AWS
3. Configure IAM e DynamoDB

### Para Desenvolvedores
1. Explore estrutura em camadas
2. Execute testes: `dotnet test MVCAngularJS.Tests`
3. Customize padrões regex

---

## 📚 Documentação

| Arquivo | Conteúdo | Tempo |
|---------|----------|-------|
| [README.md](README.md) | Visão geral, padrões regex, exemplos, extensibilidade | 15 min |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Diagramas, componentes, fluxo, padrões design | 20 min |
| [DEPLOYMENT.md](DEPLOYMENT.md) | Setup, deploy AWS, CI/CD, troubleshooting | 20 min |
| [SUMMARY.md](SUMMARY.md) | O que foi criado, funcionalidades, próximos passos | 10 min |

**Tempo Total Recomendado:** ~65 minutos para compreensão completa

---

## 🔧 Código-Fonte

### Camada de Entidades

| Arquivo | Descrição | Linhas |
|---------|-----------|--------|
| [MVCAngularJS.Entidade/Reclamacao.cs](MVCAngularJS.Entidade/Reclamacao.cs) | Entidade principal com metadados | 62 |
| [MVCAngularJS.Entidade/CategoriaReclamacao.cs](MVCAngularJS.Entidade/CategoriaReclamacao.cs) | Categoria com confiança | 70 |

**Total: 132 linhas**

### Camada de Domínio

| Arquivo | Descrição | Linhas |
|---------|-----------|--------|
| [MVCAngularJS.Dominio/PadraoClassificacao.cs](MVCAngularJS.Dominio/PadraoClassificacao.cs) | Padrão regex | 72 |
| [MVCAngularJS.Dominio/ClassificadorReclamacao.cs](MVCAngularJS.Dominio/ClassificadorReclamacao.cs) | Lógica de classificação | 385 |

**Total: 457 linhas**

### Camada de Aplicação

| Arquivo | Descrição | Linhas |
|---------|-----------|--------|
| [MVCAngularJS.Aplicacao/IRepositorioReclamacao.cs](MVCAngularJS.Aplicacao/IRepositorioReclamacao.cs) | Interface do repositório | 35 |
| [MVCAngularJS.Aplicacao/RepositorioDynamoDBReclamacao.cs](MVCAngularJS.Aplicacao/RepositorioDynamoDBReclamacao.cs) | Implementação DynamoDB | 280 |
| [MVCAngularJS.Aplicacao/ServicoClassificacao.cs](MVCAngularJS.Aplicacao/ServicoClassificacao.cs) | Serviço de orquestração | 180 |

**Total: 495 linhas**

### Função Lambda

| Arquivo | Descrição | Linhas |
|---------|-----------|--------|
| [MVCAngularJS.Lambda/FuncaoLambdaClassificadora.cs](MVCAngularJS.Lambda/FuncaoLambdaClassificadora.cs) | Handler AWS Lambda | 215 |

**Total: 215 linhas**

### Testes

| Arquivo | Descrição | Testes |
|---------|-----------|--------|
| [MVCAngularJS.Tests/ClassificadorReclamacaoTests.cs](MVCAngularJS.Tests/ClassificadorReclamacaoTests.cs) | Testes do classificador | 9 |
| [MVCAngularJS.Tests/ServicoClassificacaoTests.cs](MVCAngularJS.Tests/ServicoClassificacaoTests.cs) | Testes do serviço | 6 |

**Total: 15 testes, ~450 linhas**

### Exemplos

| Arquivo | Descrição | Linhas |
|---------|-----------|--------|
| [MVCAngularJS.Exemplo/ExemploDeUso.cs](MVCAngularJS.Exemplo/ExemploDeUso.cs) | 5 exemplos executáveis | 290 |

**Total: 290 linhas**

---

## 📊 Estatísticas

| Métrica | Valor |
|---------|-------|
| **Total de Arquivos** | 18 |
| **Total de Linhas de Código** | ~2,200 |
| **Total de Linhas de Testes** | ~450 |
| **Total de Documentação** | ~3,000 linhas |
| **Testes Implementados** | 15 |
| **Padrões Regex** | 9 |
| **Categorias Suportadas** | 3 (+ 1 desconhecida) |
| **Projetos .NET** | 6 |

---

## 🔍 Encontre o Que Precisa

### Por Categoria

#### Classificação de Reclamações
- [ClassificadorReclamacao.cs](MVCAngularJS.Dominio/ClassificadorReclamacao.cs#L85)
- [README.md - Padrões Regex](README.md#padrões-de-classificação)

#### Persistência em DynamoDB
- [RepositorioDynamoDBReclamacao.cs](MVCAngularJS.Aplicacao/RepositorioDynamoDBReclamacao.cs#L30)
- [DEPLOYMENT.md - Configurar DynamoDB](DEPLOYMENT.md#configurar-dynamodb)

#### Função Lambda
- [FuncaoLambdaClassificadora.cs](MVCAngularJS.Lambda/FuncaoLambdaClassificadora.cs)
- [DEPLOYMENT.md - Deploy Lambda](DEPLOYMENT.md#criar-função-lambda)

#### Testes
- [ClassificadorReclamacaoTests.cs](MVCAngularJS.Tests/ClassificadorReclamacaoTests.cs)
- [ServicoClassificacaoTests.cs](MVCAngularJS.Tests/ServicoClassificacaoTests.cs)

#### Injeção de Dependência
- [FuncaoLambdaClassificadora.cs - ConfigurarDependencias](MVCAngularJS.Lambda/FuncaoLambdaClassificadora.cs#L115)

#### Tratamento de Ambiguidades
- [ClassificadorReclamacao.cs - TratarAmbiguidades](MVCAngularJS.Dominio/ClassificadorReclamacao.cs#L198)
- [README.md - Tratamento de Ambiguidades](README.md#tratamento-de-ambiguidades)

---

## 🚀 Fluxo de Execução

```
┌─ 1. LEIA ──────────────────────────────────┐
│ README.md (visão geral)                    │
└────────────┬────────────────────────────────┘
             │
┌────────────▼────────────────────────────────┐
│ 2. EXPLORE CÓDIGO ──────────────────────────│
│ MVCAngularJS.Entidade/                     │
│ MVCAngularJS.Dominio/                      │
│ MVCAngularJS.Aplicacao/                    │
└────────────┬────────────────────────────────┘
             │
┌────────────▼────────────────────────────────┐
│ 3. ENTENDA TESTES ──────────────────────────│
│ MVCAngularJS.Tests/                        │
└────────────┬────────────────────────────────┘
             │
┌────────────▼────────────────────────────────┐
│ 4. EXECUTE EXEMPLOS ────────────────────────│
│ MVCAngularJS.Exemplo/ExemploDeUso.cs       │
└────────────┬────────────────────────────────┘
             │
┌────────────▼────────────────────────────────┐
│ 5. LEIA ARQUITETURA ────────────────────────│
│ ARCHITECTURE.md (detalhes técnicos)        │
└────────────┬────────────────────────────────┘
             │
┌────────────▼────────────────────────────────┐
│ 6. PREPARE DEPLOY ──────────────────────────│
│ DEPLOYMENT.md (setup AWS)                  │
└────────────────────────────────────────────┘
```

---

## 🎓 Padrões de Design Implementados

| Padrão | Localização | Benefício |
|--------|-------------|-----------|
| **Repository** | [RepositorioDynamoDBReclamacao.cs](MVCAngularJS.Aplicacao/RepositorioDynamoDBReclamacao.cs) | Abstração de dados |
| **Strategy** | [ClassificadorReclamacao.cs](MVCAngularJS.Dominio/ClassificadorReclamacao.cs) | Múltiplas estratégias de classificação |
| **Dependency Injection** | [FuncaoLambdaClassificadora.cs](MVCAngularJS.Lambda/FuncaoLambdaClassificadora.cs) | Desacoplamento |
| **Factory** | ServiceProvider em DI | Criação centralizada |

---

## 🧪 Executar Testes

```bash
# Todos os testes
dotnet test MVCAngularJS.Tests

# Teste específico
dotnet test MVCAngularJS.Tests --filter "ClassificadorReclamacao"

# Com cobertura
dotnet test MVCAngularJS.Tests /p:CollectCoverage=true
```

---

## 🛠️ Comandos Úteis

```bash
# Build
dotnet build

# Publish
dotnet publish MVCAngularJS.Lambda -c Release -o ./publish

# Test
dotnet test

# Clean
dotnet clean

# Restore
dotnet restore

# Run Exemplo
cd MVCAngularJS.Exemplo && dotnet run
```

---

## 🔗 Relacionados

### Tecnologias
- [.NET 6.0](https://dotnet.microsoft.com/download/dotnet/6.0)
- [AWS Lambda](https://docs.aws.amazon.com/lambda/)
- [DynamoDB](https://docs.aws.amazon.com/dynamodb/)
- [C# Regex](https://docs.microsoft.com/dotnet/standard/base-types/regular-expressions)

### Ferramentas
- [Visual Studio Code](https://code.visualstudio.com/)
- [AWS CLI](https://aws.amazon.com/cli/)
- [Postman](https://www.postman.com/)
- [regex101.com](https://regex101.com/)

---

## ❓ Perguntas Frequentes

### P: Por onde começo?
**R:** Leia [README.md](README.md) primeiro, depois explore [ExemploDeUso.cs](MVCAngularJS.Exemplo/ExemploDeUso.cs).

### P: Como adicionar uma nova categoria?
**R:** Consulte [README.md - Extensibilidade](README.md#extensibilidade).

### P: Como fazer deploy na AWS?
**R:** Siga [DEPLOYMENT.md](DEPLOYMENT.md).

### P: Como rodar os testes?
**R:** Execute `dotnet test MVCAngularJS.Tests`.

### P: Como modificar os padrões regex?
**R:** Edite [ClassificadorReclamacao.cs - InicializarPadroesPadrao](MVCAngularJS.Dominio/ClassificadorReclamacao.cs#L65).

### P: Como testar a Lambda localmente?
**R:** Use [AWS Lambda Test Tool](https://github.com/aws/aws-lambda-dotnet/tree/master/Tools/LambdaTestTool).

---

## 📞 Suporte e Referências

- 📖 Documentação: Consulte os 4 arquivos .md
- 💻 Código: Totalmente comentado com XML docs
- 🧪 Testes: 15 exemplos de como usar cada componente
- 📋 Exemplos: ExemploDeUso.cs com 5 casos reais

---

## ✅ Validação da Solução

- ✅ Compila sem erros
- ✅ Todos os testes passam
- ✅ Documentação completa
- ✅ Exemplos funcionais
- ✅ Padrões SOLID
- ✅ Pronto para produção

---

**Última Atualização:** 02 de Fevereiro de 2026  
**Status:** ✅ Completo  
**Versão:** 1.0.0
