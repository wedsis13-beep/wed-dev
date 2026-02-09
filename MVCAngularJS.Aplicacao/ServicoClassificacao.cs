using System;
using System.Threading.Tasks;
using MVCAngularJS.Entidade;
using MVCAngularJS.Dominio;
using Microsoft.Extensions.Logging;

namespace MVCAngularJS.Aplicacao
{
    /// <summary>
    /// Interface para o serviço de aplicação de classificação de reclamações
    /// </summary>
    public interface IServicoClassificacao
    {
        /// <summary>
        /// Classifica uma reclamação e a persiste no repositório
        /// </summary>
        Task<Reclamacao> ClassificarEPersistirAsync(string textoReclamacao, string documentoOrigem = null);

        /// <summary>
        /// Busca uma reclamação classificada
        /// </summary>
        Task<Reclamacao> ObterReclamacaoAsync(string id);
    }

    /// <summary>
    /// Serviço de aplicação que coordena a classificação de reclamações
    /// com a persistência em DynamoDB.
    /// 
    /// Responsabilidades:
    /// 1. Receber requisição de classificação
    /// 2. Invocar o classificador de domínio
    /// 3. Persistir resultado no repositório (DynamoDB)
    /// 4. Registrar logs de operação
    /// 5. Tratamento de erros e exceções
    /// 
    /// Fluxo:
    /// Lambda → ServicoClassificacao → ClassificadorReclamacao (Dominio)
    ///                              → RepositorioDynamoDB (Persistência)
    /// </summary>
    public class ServicoClassificacao : IServicoClassificacao
    {
        private readonly IClassificadorReclamacao _classificador;
        private readonly IRepositorioReclamacao _repositorio;
        private readonly ILogger<ServicoClassificacao> _logger;

        /// <summary>
        /// Inicializa uma nova instância do ServicoClassificacao
        /// </summary>
        public ServicoClassificacao(
            IClassificadorReclamacao classificador,
            IRepositorioReclamacao repositorio,
            ILogger<ServicoClassificacao> logger)
        {
            _classificador = classificador ?? throw new ArgumentNullException(nameof(classificador));
            _repositorio = repositorio ?? throw new ArgumentNullException(nameof(repositorio));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Classifica uma reclamação e a persiste automaticamente no DynamoDB
        /// </summary>
        /// <param name="textoReclamacao">Texto da reclamação a classificar</param>
        /// <param name="documentoOrigem">Identificador do documento de origem (opcional)</param>
        /// <returns>Objeto Reclamacao com classificação realizada e persistida</returns>
        public async Task<Reclamacao> ClassificarEPersistirAsync(string textoReclamacao, string documentoOrigem = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(textoReclamacao))
                    throw new ArgumentException("Texto de reclamação não pode estar vazio.", nameof(textoReclamacao));

                _logger.LogInformation(
                    "Iniciando classificação e persistência de reclamação. " +
                    "Tamanho: {0} caracteres, Origem: {1}",
                    textoReclamacao.Length, documentoOrigem ?? "Desconhecida");

                // Etapa 1: Classificação (Domínio)
                var reclamacao = _classificador.Classificar(textoReclamacao, documentoOrigem);

                if (!reclamacao.ClassificacaoRealizada)
                {
                    _logger.LogError(
                        "Erro na classificação da reclamação {0}. Erro: {1}",
                        reclamacao.Id, reclamacao.MensagemErro);

                    return reclamacao;
                }

                // Etapa 2: Persistência (Aplicação)
                var persistencioBemSucedida = await _repositorio.SalvarAsync(reclamacao);

                if (!persistencioBemSucedida)
                {
                    _logger.LogError(
                        "Falha ao persistir reclamação {0} no DynamoDB.",
                        reclamacao.Id);

                    reclamacao.MensagemErro = "Falha ao persistir no banco de dados.";
                    return reclamacao;
                }

                _logger.LogInformation(
                    "Reclamação {0} classificada e persistida com sucesso. " +
                    "Categorias: {1}",
                    reclamacao.Id, reclamacao.CategoriasIdentificadas.Count);

                return reclamacao;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Erro crítico ao classificar e persistir reclamação.");

                throw;
            }
        }

        /// <summary>
        /// Busca uma reclamação classificada pelo ID
        /// </summary>
        public async Task<Reclamacao?> ObterReclamacaoAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    throw new ArgumentException("ID não pode estar vazio.", nameof(id));

                _logger.LogInformation("Buscando reclamação {0} no repositório.", id);

                var reclamacao = await _repositorio.ObterAsync(id);

                if (reclamacao == null)
                {
                    _logger.LogWarning("Reclamação {0} não encontrada.", id);
                }

                return reclamacao;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao obter reclamação {0}.", id);
                throw;
            }
        }
    }
}
