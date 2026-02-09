# Guia de Configuração e Deployment

## 🚀 Setup Inicial

### Pré-requisitos

- .NET 6.0 SDK ou superior
- AWS CLI configurada
- Credenciais AWS com permissões para DynamoDB e Lambda

### Instalação Local

```bash
# 1. Clone ou navegue até o repositório
cd lambda-classificadora-case

# 2. Restore dependências
dotnet restore

# 3. Build completo
dotnet build

# 4. Execute os testes
dotnet test MVCAngularJS.Tests
```

---

## 📦 Deploy na AWS Lambda

### 1. Preparar Código para Lambda

```bash
# Publish para release
dotnet publish MVCAngularJS.Lambda -c Release -o ./publish
```

### 2. Empacotar

```bash
# Comprimir os binários
cd publish
zip -r function.zip .
```

### 3. Upload para S3 (opcional, para código grande)

```bash
aws s3 cp function.zip s3://seu-bucket/lambda/
```

### 4. Criar Função Lambda

```bash
aws lambda create-function \
  --function-name LambdaClassificadora \
  --runtime dotnet6 \
  --role arn:aws:iam::ACCOUNT_ID:role/lambda-execution-role \
  --handler MVCAngularJS.Lambda::MVCAngularJS.Lambda.FuncaoLambdaClassificadora::Handler \
  --zip-file fileb://function.zip \
  --timeout 30 \
  --memory-size 256 \
  --environment Variables={
    ASPNETCORE_ENVIRONMENT=Production,
    AWS_REGION=us-east-1
  }
```

### 5. Atualizar Função Existente

```bash
aws lambda update-function-code \
  --function-name LambdaClassificadora \
  --zip-file fileb://function.zip
```

---

## 🔐 Configurar Permissões IAM

### Policy para Lambda

```json
{
  "Version": "2012-10-17",
  "Statement": [
    {
      "Effect": "Allow",
      "Action": [
        "dynamodb:PutItem",
        "dynamodb:GetItem",
        "dynamodb:Query",
        "dynamodb:UpdateItem",
        "dynamodb:DeleteItem"
      ],
      "Resource": "arn:aws:dynamodb:us-east-1:ACCOUNT_ID:table/Reclamacoes"
    },
    {
      "Effect": "Allow",
      "Action": [
        "logs:CreateLogGroup",
        "logs:CreateLogStream",
        "logs:PutLogEvents"
      ],
      "Resource": "arn:aws:logs:us-east-1:ACCOUNT_ID:*"
    }
  ]
}
```

---

## 📡 Testar Função Lambda

### Via AWS CLI

```bash
# Invocação síncrona
aws lambda invoke \
  --function-name LambdaClassificadora \
  --payload '{"TextoReclamacao":"Problema com cartão de crédito","DocumentoOrigem":"doc_001.txt"}' \
  response.json

cat response.json
```

### Via API Gateway

```bash
# Criar API REST (opcional)
aws apigateway create-rest-api \
  --name ClassificadorAPI \
  --description "API para classificação de reclamações"
```

---

## 📊 Monitorar e Debugar

### CloudWatch Logs

```bash
# Ver logs em tempo real
aws logs tail /aws/lambda/LambdaClassificadora --follow

# Ver logs de data específica
aws logs filter-log-events \
  --log-group-name /aws/lambda/LambdaClassificadora \
  --start-time $(date -d '1 hour ago' +%s)000
```

### CloudWatch Metrics

```bash
# Ver duração média
aws cloudwatch get-metric-statistics \
  --namespace AWS/Lambda \
  --metric-name Duration \
  --dimensions Name=FunctionName,Value=LambdaClassificadora \
  --start-time $(date -u -d '1 day ago' +%Y-%m-%dT%H:%M:%S) \
  --end-time $(date -u +%Y-%m-%dT%H:%M:%S) \
  --period 3600 \
  --statistics Average,Maximum
```

---

## 🧪 Testes de Carga

### Via Apache Bench

```bash
# 1000 requisições, 10 concorrentes
ab -n 1000 -c 10 -p payload.json https://seu-api.amazonaws.com/classify
```

### Via k6

```javascript
// load-test.js
import http from 'k6/http';
import { check } from 'k6';

export let options = {
  vus: 10,
  duration: '30s',
};

export default function () {
  let payload = JSON.stringify({
    TextoReclamacao: 'Problema com meu cartão de crédito',
    DocumentoOrigem: 'doc_001.txt'
  });

  let response = http.post('https://seu-lambda-url/', payload, {
    headers: { 'Content-Type': 'application/json' }
  });

  check(response, {
    'status is 200': (r) => r.status === 200,
  });
}
```

Executar:
```bash
k6 run load-test.js
```

---

## 🔄 CI/CD com GitHub Actions

### .github/workflows/deploy.yml

```yaml
name: Deploy Lambda

on:
  push:
    branches: [main]

jobs:
  build-and-deploy:
    runs-on: ubuntu-latest

    steps:
      - uses: actions/checkout@v2

      - name: Setup .NET
        uses: actions/setup-dotnet@v1
        with:
          dotnet-version: '6.0.x'

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build -c Release

      - name: Test
        run: dotnet test MVCAngularJS.Tests

      - name: Publish
        run: dotnet publish MVCAngularJS.Lambda -c Release -o ./publish

      - name: Zip Package
        run: |
          cd publish
          zip -r ../function.zip .

      - name: Deploy to AWS
        env:
          AWS_ACCESS_KEY_ID: ${{ secrets.AWS_ACCESS_KEY_ID }}
          AWS_SECRET_ACCESS_KEY: ${{ secrets.AWS_SECRET_ACCESS_KEY }}
        run: |
          aws lambda update-function-code \
            --function-name LambdaClassificadora \
            --zip-file fileb://function.zip \
            --region us-east-1
```

---

## 📈 Otimizações para Produção

### 1. Aumentar Timeout

```bash
aws lambda update-function-configuration \
  --function-name LambdaClassificadora \
  --timeout 60
```

### 2. Aumentar Memória (melhora CPU)

```bash
aws lambda update-function-configuration \
  --function-name LambdaClassificadora \
  --memory-size 512
```

### 3. Habilitar X-Ray

```bash
aws lambda update-function-configuration \
  --function-name LambdaClassificadora \
  --tracing-config Mode=Active
```

### 4. Usar Ephemeral Storage

```bash
aws lambda update-function-configuration \
  --function-name LambdaClassificadora \
  --ephemeral-storage Size=512
```

---

## 🆘 Troubleshooting

### Erro: "Unable to load type"

**Solução:** Certificar-se que todas as dependências estão incluídas no zip

```bash
# Verificar conteúdo do publish
ls -la publish/
```

### Erro: "Access Denied" ao DynamoDB

**Solução:** Verificar IAM role da Lambda

```bash
# Listar policies da role
aws iam list-role-policies --role-name lambda-execution-role
```

### Timeout da Lambda

**Solução:** Aumentar timeout ou otimizar código

```bash
# Ver duração média
aws cloudwatch get-metric-statistics \
  --namespace AWS/Lambda \
  --metric-name Duration \
  --dimensions Name=FunctionName,Value=LambdaClassificadora \
  --start-time $(date -u -d '1 hour ago' +%Y-%m-%dT%H:%M:%S) \
  --end-time $(date -u +%Y-%m-%dT%H:%M:%S) \
  --period 60 \
  --statistics Average,Maximum
```

---

## 📝 Logs de Exemplo

### Sucesso

```
[INFO] Iniciando classificação da reclamação 550e8400-e29b-41d4-a716-446655440000. Tamanho do texto: 85 caracteres.
[DEBUG] Padrão encontrado para categoria 'Banco'. Texto: 'cartão', Confiança: 0.85
[INFO] Classificação concluída para reclamação 550e8400-e29b-41d4-a716-446655440000. Categorias identificadas: 1
[INFO] Reclamação 550e8400-e29b-41d4-a716-446655440000 salva com sucesso no DynamoDB. Categorias: 1
```

### Erro

```
[WARNING] Tentativa de classificar reclamação com texto vazio.
[ERROR] Erro ao salvar reclamação 550e8400-e29b-41d4-a716-446655440000 no DynamoDB.
```

---

**Última Atualização:** 02 de Fevereiro de 2026
