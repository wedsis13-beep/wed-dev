using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MVCAngularJS.Entidade;

namespace MVCAngularJS.Aplicacao
{
    /// <summary>
    /// Interface para persistência de reclamações em DynamoDB
    /// </summary>
    public interface IRepositorioReclamacao
    {
        /// <summary>
        /// Salva uma reclamação no DynamoDB
        /// </summary>
        Task<bool> SalvarAsync(Reclamacao reclamacao);

        /// <summary>
        /// Recupera uma reclamação do DynamoDB
        /// </summary>
        Task<Reclamacao?> ObterAsync(string id);

        /// <summary>
        /// Lista reclamações por categoria
        /// </summary>
        Task<List<Reclamacao>> ListarPorCategoriaAsync(string categoria);

        /// <summary>
        /// Atualiza uma reclamação existente
        /// </summary>
        Task<bool> AtualizarAsync(Reclamacao reclamacao);

        /// <summary>
        /// Deleta uma reclamação
        /// </summary>
        Task<bool> DeletarAsync(string id);
    }
}
