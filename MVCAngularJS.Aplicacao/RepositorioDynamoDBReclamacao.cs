using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DocumentModel;
using MVCAngularJS.Entidade;
using Microsoft.Extensions.Logging;

namespace MVCAngularJS.Aplicacao
{
    /// <summary>
    /// Implementação do repositório de reclamações usando DynamoDB.
    /// 
    /// Estrutura da tabela DynamoDB:
    /// - Partition Key: Id (String)
    /// - Sort Key: DataCriacao (DateTime)
    /// - Global Secondary Index: Categoria (para busca por categoria)
    /// 
    /// Exemplo de item armazenado:
    /// {
    ///   "Id": "550e8400-e29b-41d4-a716-446655440000",
    ///   "Texto": "Reclamação sobre cobranças duplicadas no cartão",
    ///   "DocumentoOrigem": "doc_123456",
    ///   "DataCriacao": "2026-02-02T10:30:00Z",
    ///   "DataAtualizacao": "2026-02-02T10:35:00Z",
    ///   "ClassificacaoRealizada": true,
    ///   "CategoriasIdentificadas": [
    ///     {
    ///       "Categoria": "Banco",
    ///       "Confianca": 0.85,
    ///       "PadraoEncontrado": "cartão",
    ///       "TextoEncontrado": "cartão"
    ///     }
    ///   ]
    /// }
    /// </summary>
    public class RepositorioDynamoDBReclamacao : IRepositorioReclamacao
    {
        private readonly IAmazonDynamoDB _dynamoDBClient;
        private readonly ILogger<RepositorioDynamoDBReclamacao> _logger;
        private const string NomeTabelaReclamacoes = "Reclamacoes";

        public RepositorioDynamoDBReclamacao(
            IAmazonDynamoDB dynamoDBClient,
            ILogger<RepositorioDynamoDBReclamacao> logger)
        {
            _dynamoDBClient = dynamoDBClient ?? throw new ArgumentNullException(nameof(dynamoDBClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Salva uma nova reclamação no DynamoDB
        /// </summary>
        public async Task<bool> SalvarAsync(Reclamacao reclamacao)
        {
            // Este repositório contém implementação de exemplo para integração com DynamoDB.
            // Para o propósito deste case de entrevista, o acesso real a DynamoDB foi
            // desativado. Use `RepositorioEmMemoriaReclamacao` para execução local.
            
            throw new NotImplementedException("Acesso ao DynamoDB desativado neste sample. Use RepositorioEmMemoriaReclamacao.");
        }

        /// <summary>
        /// Recupera uma reclamação do DynamoDB pelo ID
        /// </summary>
        public async Task<Reclamacao?> ObterAsync(string id)
        {
            throw new NotImplementedException("Acesso ao DynamoDB desativado neste sample. Use RepositorioEmMemoriaReclamacao.");
        }

        /// <summary>
        /// Lista reclamações por categoria usando Scan (simplificado)
        /// Nota: Em produção, use Global Secondary Index para melhor performance
        /// </summary>
        public async Task<List<Reclamacao>> ListarPorCategoriaAsync(string categoria)
        {
            throw new NotImplementedException("Acesso ao DynamoDB desativado neste sample. Use RepositorioEmMemoriaReclamacao.");
        }

        /// <summary>
        /// Atualiza uma reclamação existente no DynamoDB
        /// </summary>
        public async Task<bool> AtualizarAsync(Reclamacao reclamacao)
        {
            throw new NotImplementedException("Acesso ao DynamoDB desativado neste sample. Use RepositorioEmMemoriaReclamacao.");
        }

        /// <summary>
        /// Deleta uma reclamação do DynamoDB
        /// </summary>
        public async Task<bool> DeletarAsync(string id)
        {
            throw new NotImplementedException("Acesso ao DynamoDB desativado neste sample. Use RepositorioEmMemoriaReclamacao.");
        }

        /// <summary>
        /// Converte uma entidade Reclamacao para Document do DynamoDB
        /// </summary>
        private Document ConverterReclamacaoParaDocument(Reclamacao reclamacao)
        {
            var doc = new Document();

            doc["Id"] = reclamacao.Id;
            doc["Texto"] = reclamacao.Texto;
            doc["DocumentoOrigem"] = reclamacao.DocumentoOrigem;
            doc["DataCriacao"] = reclamacao.DataCriacao;
            doc["DataAtualizacao"] = reclamacao.DataAtualizacao;
            doc["ClassificacaoRealizada"] = reclamacao.ClassificacaoRealizada;

            if (!string.IsNullOrEmpty(reclamacao.MensagemErro))
                doc["MensagemErro"] = reclamacao.MensagemErro;

            // Serializa as categorias como lista de documents
            var categoriasDoc = new List<Document>();
            foreach (var cat in reclamacao.CategoriasIdentificadas)
            {
                var catDoc = new Document();
                catDoc["Categoria"] = cat.Categoria.ToString();
                catDoc["Confianca"] = cat.Confianca;
                catDoc["PadraoEncontrado"] = cat.PadraoEncontrado;
                catDoc["TextoEncontrado"] = cat.TextoEncontrado;

                categoriasDoc.Add(catDoc);
            }

            doc["CategoriasIdentificadas"] = categoriasDoc;

            return doc;
        }

        /// <summary>
        /// Converte um Document do DynamoDB para entidade Reclamacao
        /// </summary>
        private Reclamacao ConverterDocumentParaReclamacao(Document doc)
        {
            var reclamacao = new Reclamacao
            {
                Id = doc["Id"].AsString(),
                Texto = doc["Texto"].AsString(),
                DocumentoOrigem = doc["DocumentoOrigem"].AsString(),
                DataCriacao = DateTime.Parse(doc["DataCriacao"].AsString()),
                DataAtualizacao = DateTime.Parse(doc["DataAtualizacao"].AsString()),
                ClassificacaoRealizada = doc["ClassificacaoRealizada"].AsBoolean(),
                MensagemErro = doc.ContainsKey("MensagemErro") ? doc["MensagemErro"].AsString() : null
            };

            // Desserializa as categorias
            if (doc.ContainsKey("CategoriasIdentificadas"))
            {
                var categoriasDoc = doc["CategoriasIdentificadas"].AsListOfDocument();
                foreach (var catDoc in categoriasDoc)
                {
                    var categoria = new CategoriaReclamacao(
                        categoria: (CategoriaReclamacao.TipoCategoria)Enum.Parse(
                            typeof(CategoriaReclamacao.TipoCategoria),
                            catDoc["Categoria"].AsString()),
                        confianca: catDoc["Confianca"].AsDouble(),
                        padraoEncontrado: catDoc["PadraoEncontrado"].AsString(),
                        textoEncontrado: catDoc["TextoEncontrado"].AsString()
                    );

                    reclamacao.CategoriasIdentificadas.Add(categoria);
                }
            }

            return reclamacao;
        }
    }
}
