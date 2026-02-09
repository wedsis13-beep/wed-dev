using System;
using System.Collections.Generic;

namespace MVCAngularJS.Entidade
{
    /// <summary>
    /// Entidade que representa uma reclamação extraída de um documento.
    /// Contém metadados da reclamação e o resultado da classificação.
    /// </summary>
    public class Reclamacao
    {
        /// <summary>
        /// Identificador único da reclamação (GUID)
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// Texto da reclamação a ser classificado
        /// </summary>
        public string Texto { get; set; }

        /// <summary>
        /// Documento de origem da reclamação
        /// </summary>
        public string DocumentoOrigem { get; set; }

        /// <summary>
        /// Data de criação da reclamação
        /// </summary>
        public DateTime DataCriacao { get; set; }

        /// <summary>
        /// Categorias identificadas pela classificação
        /// </summary>
        public List<CategoriaReclamacao> CategoriasIdentificadas { get; set; }

        /// <summary>
        /// Indicador de sucesso na classificação
        /// </summary>
        public bool ClassificacaoRealizada { get; set; }

        /// <summary>
        /// Mensagem de erro, se houver
        /// </summary>
        public string MensagemErro { get; set; }

        /// <summary>
        /// Data da última atualização
        /// </summary>
        public DateTime DataAtualizacao { get; set; }

        public Reclamacao()
        {
            Id = Guid.NewGuid().ToString();
            DataCriacao = DateTime.UtcNow;
            DataAtualizacao = DateTime.UtcNow;
            CategoriasIdentificadas = new List<CategoriaReclamacao>();
            ClassificacaoRealizada = false;
        }
    }
}
