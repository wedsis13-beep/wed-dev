using System;
using System.Threading.Tasks;
using Amazon.Lambda.Core;
using Amazon.DynamoDBv2;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using MVCAngularJS.Aplicacao;
using MVCAngularJS.Dominio;

namespace MVCAngularJS.Lambda
{
    /// <summary>
    /// Payload de entrada para a função Lambda
    /// </summary>
    public class RequestoClassificacao
    {
        /// <summary>
        /// Texto da reclamação a ser classificada
        /// </summary>
        public string TextoReclamacao { get; set; }

        /// <summary>
        /// Identificador do documento de origem
        /// </summary>
        public string DocumentoOrigem { get; set; }

        /// <summary>
        /// Identificador único da requisição para rastreamento
        /// </summary>
        public string IdRequisicao { get; set; }
    }

    /// <summary>
    /// Payload de resposta da função Lambda
    /// </summary>
    public class RespostaClassificacao
    {
        /// <summary>
        /// Indica se a operação foi bem-sucedida
        /// </summary>
        public bool Sucesso { get; set; }

        /// <summary>
        /// ID da reclamação criada/processada
        /// </summary>
        public string IdReclamacao { get; set; }

        /// <summary>
        /// Categorias identificadas
        /// </summary>
        public string[] CategoriasEncontradas { get; set; }

        /// <summary>
        /// Níveis de confiança para cada categoria
        /// </summary>
        public double[] NiveisConfianca { get; set; }

        /// <summary>
        /// Mensagem de resposta ou erro
        /// </summary>
        public string Mensagem { get; set; }

        /// <summary>
        /// Tempo de processamento em milissegundos
        /// </summary>
        public long TempoProcessamento { get; set; }
    }

    /// <summary>
    /// Função Lambda para classificação de reclamações.
    /// 
    /// Fluxo de execução:
    /// 1. Recebe evento SQS/API Gateway com texto de reclamação
    /// 2. Injeta dependências (Classificador, Repositório, Logger)
    /// 3. Invoca ServicoClassificacao.ClassificarEPersistirAsync
    /// 4. Persiste resultado em DynamoDB
    /// 5. Retorna resposta com categorias e confiança
    /// 
    /// Exemplo de invocação via AWS CLI:
    /// aws lambda invoke \
    ///   --function-name LambdaClassificadora \
    ///   --payload '{"TextoReclamacao": "Cobranças duplicadas no cartão de crédito"}' \
    ///   response.json
    /// 
    /// Exemplo de resposta:
    /// {
    ///   "Sucesso": true,
    ///   "IdReclamacao": "550e8400-e29b-41d4-a716-446655440000",
    ///   "CategoriasEncontradas": ["Banco"],
    ///   "NiveisConfianca": [0.85],
    ///   "Mensagem": "Classificação realizada com sucesso.",
    ///   "TempoProcessamento": 245
    /// }
    /// </summary>
    public class FuncaoLambdaClassificadora
    {
        private readonly IServicoClassificacao _servicoClassificacao;
        private readonly ILogger<FuncaoLambdaClassificadora> _logger;

        // Variável estática para manter as dependências entre invocações (container quente)
        private static ServiceProvider _serviceProvider;

        public FuncaoLambdaClassificadora()
        {
            // Configuração de DI na primeira invocação
            if (_serviceProvider == null)
            {
                ConfigurarDependencias();
            }

            _servicoClassificacao = _serviceProvider.GetRequiredService<IServicoClassificacao>();
            _logger = _serviceProvider.GetRequiredService<ILogger<FuncaoLambdaClassificadora>>();
        }

        /// <summary>
        /// Configura o container de injeção de dependências
        /// </summary>
        private static void ConfigurarDependencias()
        {
            var services = new ServiceCollection();

            // Registra o cliente DynamoDB
            services.AddSingleton<IAmazonDynamoDB>(provider =>
            {
                var config = new AmazonDynamoDBConfig
                {
                    RegionEndpoint = Amazon.RegionEndpoint.USEast1 // Ajuste conforme sua região
                };

                return new AmazonDynamoDBClient(config);
            });

            // Registra logging
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
            });

            // Registra classificador de domínio
            services.AddScoped<IClassificadorReclamacao, ClassificadorReclamacao>();

            // Registra repositório em memória para execução local (sample de entrevista)
            services.AddScoped<IRepositorioReclamacao, RepositorioEmMemoriaReclamacao>();

            // Registra serviço de aplicação
            services.AddScoped<IServicoClassificacao, ServicoClassificacao>();

            _serviceProvider = services.BuildServiceProvider();
        }

        /// <summary>
        /// Manipulador principal da função Lambda
        /// </summary>
        /// <param name="request">Requisição contendo texto da reclamação</param>
        /// <param name="context">Contexto de execução da Lambda</param>
        /// <returns>Resposta com resultado da classificação</returns>
        public async Task<RespostaClassificacao> Handler(RequestoClassificacao request, ILambdaContext context)
        {
            var inicioExecucao = DateTime.UtcNow;

            try
            {
                // Validação de entrada
                if (request == null || string.IsNullOrWhiteSpace(request.TextoReclamacao))
                {
                    _logger.LogWarning("Requisição inválida ou vazia recebida na Lambda.");

                    return new RespostaClassificacao
                    {
                        Sucesso = false,
                        Mensagem = "Texto de reclamação não pode estar vazio.",
                        TempoProcessamento = (DateTime.UtcNow - inicioExecucao).Milliseconds
                    };
                }

                _logger.LogInformation(
                    "Lambda acionada para classificar reclamação. " +
                    "ID Requisição: {0}, Tamanho texto: {1}",
                    request.IdRequisicao ?? "N/A", request.TextoReclamacao.Length);

                // Invoca serviço de classificação
                var reclamacao = await _servicoClassificacao.ClassificarEPersistirAsync(
                    request.TextoReclamacao,
                    request.DocumentoOrigem
                );

                // Monta resposta
                var resposta = new RespostaClassificacao
                {
                    Sucesso = reclamacao.ClassificacaoRealizada,
                    IdReclamacao = reclamacao.Id,
                    Mensagem = reclamacao.ClassificacaoRealizada
                        ? "Classificação realizada com sucesso."
                        : $"Erro na classificação: {reclamacao.MensagemErro}",
                    TempoProcessamento = (DateTime.UtcNow - inicioExecucao).Milliseconds
                };

                // Extrai categorias e confiança
                if (reclamacao.CategoriasIdentificadas.Count > 0)
                {
                    resposta.CategoriasEncontradas = new string[reclamacao.CategoriasIdentificadas.Count];
                    resposta.NiveisConfianca = new double[reclamacao.CategoriasIdentificadas.Count];

                    for (int i = 0; i < reclamacao.CategoriasIdentificadas.Count; i++)
                    {
                        resposta.CategoriasEncontradas[i] = reclamacao.CategoriasIdentificadas[i].Categoria.ToString();
                        resposta.NiveisConfianca[i] = reclamacao.CategoriasIdentificadas[i].Confianca;
                    }
                }

                _logger.LogInformation(
                    "Requisição {0} processada com sucesso. " +
                    "Tempo: {1}ms, Categorias encontradas: {2}",
                    request.IdRequisicao ?? "N/A",
                    resposta.TempoProcessamento,
                    resposta.CategoriasEncontradas?.Length ?? 0);

                return resposta;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Erro crítico na Lambda ao processar requisição {0}",
                    request?.IdRequisicao ?? "desconhecida");

                return new RespostaClassificacao
                {
                    Sucesso = false,
                    Mensagem = $"Erro ao processar requisição: {ex.Message}",
                    TempoProcessamento = (DateTime.UtcNow - inicioExecucao).Milliseconds
                };
            }
        }
    }
}
