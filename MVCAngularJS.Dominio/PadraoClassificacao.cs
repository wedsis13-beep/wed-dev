using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using MVCAngularJS.Entidade;
using Microsoft.Extensions.Logging;

namespace MVCAngularJS.Dominio
{
    /// <summary>
    /// Define um padrão de classificação com regras regex para uma categoria
    /// </summary>
    public class PadraoClassificacao
    {
        /// <summary>
        /// Categoria a ser classificada
        /// </summary>
        public CategoriaReclamacao.TipoCategoria Categoria { get; set; }

        /// <summary>
        /// Padrão regex para identificar a categoria
        /// </summary>
        public string Padrao { get; set; }

        /// <summary>
        /// Nível de confiança padrão para este padrão (0 a 1)
        /// </summary>
        public double ConfiancaPadrao { get; set; }

        /// <summary>
        /// Opções do regex (ex: IgnoreCase, Multiline)
        /// </summary>
        public RegexOptions Opcoes { get; set; }

        /// <summary>
        /// Descrição do padrão para logging
        /// </summary>
        public string Descricao { get; set; }

        public PadraoClassificacao()
        {
            Opcoes = RegexOptions.IgnoreCase | RegexOptions.Multiline;
        }

        public PadraoClassificacao(
            CategoriaReclamacao.TipoCategoria categoria,
            string padrao,
            double confianca,
            string descricao)
            : this()
        {
            Categoria = categoria;
            Padrao = padrao;
            ConfiancaPadrao = confianca;
            Descricao = descricao;
        }

        /// <summary>
        /// Verifica se o padrão corresponde ao texto
        /// </summary>
        public bool Corresponde(string texto, out Match match)
        {
            match = null;

            if (string.IsNullOrWhiteSpace(texto) || string.IsNullOrWhiteSpace(Padrao))
                return false;

            try
            {
                var regex = new Regex(Padrao, Opcoes);
                match = regex.Match(texto);
                return match.Success;
            }
            catch (ArgumentException ex)
            {
                throw new InvalidOperationException(
                    $"Padrão regex inválido para categoria '{Categoria}': {Padrao}", ex);
            }
        }
    }
}
