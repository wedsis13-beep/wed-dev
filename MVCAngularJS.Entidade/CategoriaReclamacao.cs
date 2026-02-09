using System;

namespace MVCAngularJS.Entidade
{
    /// <summary>
    /// Representa uma categoria de reclamação com sua confiança de classificação.
    /// </summary>
    public class CategoriaReclamacao
    {
        /// <summary>
        /// Tipos de categorias suportadas
        /// </summary>
        public enum TipoCategoria
        {
            Banco = 1,
            Telefonia = 2,
            Energia = 3,
            Desconhecida = 4
        }

        /// <summary>
        /// Categoria identificada
        /// </summary>
        public TipoCategoria Categoria { get; set; }

        /// <summary>
        /// Nível de confiança da classificação (0 a 1)
        /// </summary>
        public double Confianca { get; set; }

        /// <summary>
        /// Padrão regex que correspondeu
        /// </summary>
        public string PadraoEncontrado { get; set; }

        /// <summary>
        /// Texto que correspondeu ao padrão
        /// </summary>
        public string TextoEncontrado { get; set; }

        /// <summary>
        /// Inicializa uma nova categoria de reclamação
        /// </summary>
        public CategoriaReclamacao()
        {
            Categoria = TipoCategoria.Desconhecida;
            Confianca = 0.0;
        }

        /// <summary>
        /// Inicializa uma nova categoria com valores específicos
        /// </summary>
        public CategoriaReclamacao(TipoCategoria categoria, double confianca, string padraoEncontrado, string textoEncontrado)
        {
            Categoria = categoria;
            Confianca = confianca;
            PadraoEncontrado = padraoEncontrado;
            TextoEncontrado = textoEncontrado;
        }

        public override string ToString()
        {
            return $"{Categoria} (Confiança: {Confianca:P0}) - Encontrado: '{TextoEncontrado}'";
        }
    }
}
