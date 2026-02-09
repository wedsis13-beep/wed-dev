using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MVCAngularJS.Entidade;
using Microsoft.Extensions.Logging;

namespace MVCAngularJS.Dominio
{
    /// <summary>
    /// Interface para o classificador de reclamações
    /// </summary>
    public interface IClassificadorReclamacao
    {
        /// <summary>
        /// Classifica uma reclamação baseado em padrões regex
        /// </summary>
        Reclamacao Classificar(string textoReclamacao, string documentoOrigem = null);

        /// <summary>
        /// Obtém todos os padrões de classificação registrados
        /// </summary>
        List<PadraoClassificacao> ObterPadroes();

        /// <summary>
        /// Registra um novo padrão de classificação
        /// </summary>
        void RegistrarPadrao(PadraoClassificacao padrao);
    }

    /// <summary>
    /// Classificador de reclamações que utiliza regex para categorizar textos.
    /// 
    /// Funcionamento:
    /// 1. Recebe texto de reclamação como entrada
    /// 2. Aplica múltiplos padrões regex para identificar categorias
    /// 3. Trata ambiguidades (múltiplas categorias encontradas)
    /// 4. Retorna lista de categorias com níveis de confiança
    /// 5. Registra logs de processo
    /// 
    /// Exemplo de padrões:
    /// - Banco: palavras-chave como "cartão", "crédito", "débito", "agência"
    /// - Telefonia: "telefonista", "chamada", "telefônico", "operadora"
    /// - Energia: "fatura", "luz", "eletricidade", "consumo", "medidor"
    /// </summary>
    public class ClassificadorReclamacao : IClassificadorReclamacao
    {
        private readonly ILogger<ClassificadorReclamacao> _logger;
        private List<PadraoClassificacao> _padroes;

        /// <summary>
        /// Limite mínimo de confiança para considerar uma classificação válida
        /// </summary>
        private const double ConfiancaMinima = 0.5;

        public ClassificadorReclamacao(ILogger<ClassificadorReclamacao> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _padroes = new List<PadraoClassificacao>();
            InicializarPadroesPadrao();
        }

        /// <summary>
        /// Inicializa os padrões padrão de classificação
        /// </summary>
        private void InicializarPadroesPadrao()
        {
            // Padrões para categoria BANCO
            RegistrarPadrao(new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Banco,
                padrao: @"\b(cartão|crédito|débito|agência|banco|empréstimo|financiamento|juros|tarifas?)\b",
                confianca: 0.85,
                descricao: "Palavras-chave para reclamações de Banco"
            ));

            RegistrarPadrao(new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Banco,
                padrao: @"\b(chequera|cheque|conta\s+corrente|conta\s+poupança|operação\s+bancária)\b",
                confianca: 0.90,
                descricao: "Termos específicos de operações bancárias"
            ));

            // Padrões para categoria TELEFONIA
            RegistrarPadrao(new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Telefonia,
                padrao: @"\b(telefone|celular|smartphone|plano\s+de\s+dados|operadora|telefonista|chamada|SMS|WhatsApp)\b",
                confianca: 0.85,
                descricao: "Palavras-chave para reclamações de Telefonia"
            ));

            RegistrarPadrao(new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Telefonia,
                padrao: @"\b(fone|comunicação|sinal|antena|roaming|cobertura|minutos|pacotes?|franquia)\b",
                confianca: 0.80,
                descricao: "Termos técnicos de telefonia"
            ));

            // Padrões para categoria ENERGIA
            RegistrarPadrao(new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Energia,
                padrao: @"\b(fatura|luz|eletricidade|consumo|medidor|kWh|volt|ampere|energia|elétrica)\b",
                confianca: 0.85,
                descricao: "Palavras-chave para reclamações de Energia"
            ));

            RegistrarPadrao(new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Energia,
                padrao: @"\b(distribuidor\s+de\s+energia|fatura\s+de\s+energia|ligação\s+ilegal|bloco\s+de\s+rua)\b",
                confianca: 0.90,
                descricao: "Termos específicos de fornecimento de energia"
            ));

            _logger.LogInformation("Padrões padrão de classificação inicializados com sucesso. Total: {0} padrões.", _padroes.Count);
        }

        /// <summary>
        /// Classifica uma reclamação baseado em padrões regex
        /// </summary>
        /// <param name="textoReclamacao">Texto da reclamação a classificar</param>
        /// <param name="documentoOrigem">Identificador do documento de origem (opcional)</param>
        /// <returns>Objeto Reclamacao com categorias classificadas</returns>
        public Reclamacao Classificar(string textoReclamacao, string documentoOrigem = null)
        {
            var reclamacao = new Reclamacao
            {
                Texto = textoReclamacao,
                DocumentoOrigem = documentoOrigem ?? "Desconhecido"
            };

            try
            {
                if (string.IsNullOrWhiteSpace(textoReclamacao))
                {
                    reclamacao.MensagemErro = "Texto de reclamação não pode estar vazio.";
                    _logger.LogWarning("Tentativa de classificar reclamação com texto vazio.");
                    return reclamacao;
                }

                _logger.LogInformation(
                    "Iniciando classificação da reclamação {0}. Tamanho do texto: {1} caracteres.",
                    reclamacao.Id, textoReclamacao.Length);

                // Verifica todas as categorias
                var categoriasEncontradas = new List<CategoriaReclamacao>();

                foreach (var padrao in _padroes)
                {
                    if (padrao.Corresponde(textoReclamacao, out Match match))
                    {
                        var categoria = new CategoriaReclamacao(
                            categoria: padrao.Categoria,
                            confianca: padrao.ConfiancaPadrao,
                            padraoEncontrado: padrao.Padrao,
                            textoEncontrado: match.Value
                        );

                        categoriasEncontradas.Add(categoria);

                        _logger.LogDebug(
                            "Padrão encontrado para categoria '{0}'. Texto: '{1}', Confiança: {2}",
                            padrao.Categoria, match.Value, padrao.ConfiancaPadrao);
                    }
                }

                // Trata casos ambíguos
                reclamacao.CategoriasIdentificadas = TratarAmbiguidades(categoriasEncontradas);

                if (!reclamacao.CategoriasIdentificadas.Any())
                {
                    // Nenhuma categoria encontrada - marca como desconhecida
                    reclamacao.CategoriasIdentificadas.Add(
                        new CategoriaReclamacao(
                            categoria: CategoriaReclamacao.TipoCategoria.Desconhecida,
                            confianca: 0.0,
                            padraoEncontrado: "Nenhum padrão encontrado",
                            textoEncontrado: "N/A"
                        )
                    );

                    _logger.LogWarning(
                        "Nenhuma categoria identificada para reclamação {0}.", reclamacao.Id);
                }

                reclamacao.ClassificacaoRealizada = true;
                reclamacao.DataAtualizacao = DateTime.UtcNow;

                _logger.LogInformation(
                    "Classificação concluída para reclamação {0}. Categorias identificadas: {1}",
                    reclamacao.Id, reclamacao.CategoriasIdentificadas.Count);

                return reclamacao;
            }
            catch (Exception ex)
            {
                reclamacao.ClassificacaoRealizada = false;
                reclamacao.MensagemErro = ex.Message;

                _logger.LogError(ex,
                    "Erro ao classificar reclamação {0}. Mensagem: {1}",
                    reclamacao.Id, ex.Message);

                return reclamacao;
            }
        }

        /// <summary>
        /// Trata casos ambíguos onde múltiplas categorias foram identificadas.
        /// 
        /// Estratégia:
        /// 1. Agrupa por categoria
        /// 2. Calcula confiança agregada (máxima)
        /// 3. Filtra por confiança mínima
        /// 4. Ordena por confiança decrescente
        /// 5. Limita resultado a máximo de categorias viáveis
        /// </summary>
        private List<CategoriaReclamacao> TratarAmbiguidades(List<CategoriaReclamacao> categoriasEncontradas)
        {
            if (!categoriasEncontradas.Any())
                return new List<CategoriaReclamacao>();

            // Agrupa por categoria e seleciona a de maior confiança
            var categoriasAgrupadas = categoriasEncontradas
                .GroupBy(c => c.Categoria)
                .Select(g => g.OrderByDescending(c => c.Confianca).First())
                .ToList();

            // Filtra por confiança mínima
            var categoriasValidas = categoriasAgrupadas
                .Where(c => c.Confianca >= ConfiancaMinima)
                .OrderByDescending(c => c.Confianca)
                .ToList();

            if (!categoriasValidas.Any())
            {
                _logger.LogWarning(
                    "Categorias encontradas, mas todas abaixo da confiança mínima ({0}). " +
                    "Total de categorias descartadas: {1}",
                    ConfiancaMinima, categoriasAgrupadas.Count);

                // Retorna a de maior confiança mesmo que abaixo do mínimo
                return new List<CategoriaReclamacao> { categoriasAgrupadas.First() };
            }

            // Limita a máximo 3 categorias para evitar ambiguidade excessiva
            const int MaximoCategorias = 3;
            var resultado = categoriasValidas.Take(MaximoCategorias).ToList();

            if (categoriasValidas.Count > MaximoCategorias)
            {
                _logger.LogInformation(
                    "Reclamação com múltiplas categorias viáveis. " +
                    "Total encontradas: {0}, retornadas: {1}",
                    categoriasValidas.Count, resultado.Count);
            }

            return resultado;
        }

        /// <summary>
        /// Obtém todos os padrões registrados
        /// </summary>
        public List<PadraoClassificacao> ObterPadroes()
        {
            return new List<PadraoClassificacao>(_padroes);
        }

        /// <summary>
        /// Registra um novo padrão de classificação
        /// </summary>
        public void RegistrarPadrao(PadraoClassificacao padrao)
        {
            if (padrao == null)
                throw new ArgumentNullException(nameof(padrao));

            if (string.IsNullOrWhiteSpace(padrao.Padrao))
                throw new ArgumentException("Padrão regex não pode estar vazio.", nameof(padrao));

            // Valida o padrão regex
            try
            {
                new Regex(padrao.Padrao, padrao.Opcoes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Padrão regex inválido: {0}", padrao.Padrao);
                throw new ArgumentException("Padrão regex inválido.", nameof(padrao), ex);
            }

            _padroes.Add(padrao);
            _logger.LogInformation(
                "Novo padrão registrado. Categoria: {0}, Descrição: {1}",
                padrao.Categoria, padrao.Descricao);
        }
    }
}
