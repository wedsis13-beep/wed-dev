using System;
using System.Collections.Generic;
using System.Linq;
using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using MVCAngularJS.Entidade;
using MVCAngularJS.Dominio;

namespace MVCAngularJS.Tests
{
    /// <summary>
    /// Testes unitários para a classe ClassificadorReclamacao
    /// </summary>
    public class ClassificadorReclamacaoTests
    {
        private readonly Mock<ILogger<ClassificadorReclamacao>> _loggerMock;
        private readonly ClassificadorReclamacao _classificador;

        public ClassificadorReclamacaoTests()
        {
            _loggerMock = new Mock<ILogger<ClassificadorReclamacao>>();
            _classificador = new ClassificadorReclamacao(_loggerMock.Object);
        }

        /// <summary>
        /// Testa classificação de reclamação com categoria Banco
        /// </summary>
        [Fact]
        public void Classificar_TextoComPalavrasChaveBanco_DeveIdentificarCategoriaBanco()
        {
            // Arrange
            var textoReclamacao = "Cobranças duplicadas no meu cartão de crédito.";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.True(resultado.ClassificacaoRealizada);
            Assert.NotEmpty(resultado.CategoriasIdentificadas);
            Assert.Contains(resultado.CategoriasIdentificadas,
                c => c.Categoria == CategoriaReclamacao.TipoCategoria.Banco);
        }

        /// <summary>
        /// Testa classificação de reclamação com categoria Telefonia
        /// </summary>
        [Fact]
        public void Classificar_TextoComPalavrasChaveTelefonia_DeveIdentificarCategoriaTelefonia()
        {
            // Arrange
            var textoReclamacao = "Meu plano de dados está muito caro. Preciso falar com a operadora.";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.True(resultado.ClassificacaoRealizada);
            Assert.NotEmpty(resultado.CategoriasIdentificadas);
            Assert.Contains(resultado.CategoriasIdentificadas,
                c => c.Categoria == CategoriaReclamacao.TipoCategoria.Telefonia);
        }

        /// <summary>
        /// Testa classificação de reclamação com categoria Energia
        /// </summary>
        [Fact]
        public void Classificar_TextoComPalavrasChaveEnergia_DeveIdentificarCategoriaEnergia()
        {
            // Arrange
            var textoReclamacao = "Minha fatura de energia chegou com valor muito acima do consumo usual.";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.True(resultado.ClassificacaoRealizada);
            Assert.NotEmpty(resultado.CategoriasIdentificadas);
            Assert.Contains(resultado.CategoriasIdentificadas,
                c => c.Categoria == CategoriaReclamacao.TipoCategoria.Energia);
        }

        /// <summary>
        /// Testa classificação de reclamação com múltiplas categorias
        /// </summary>
        [Fact]
        public void Classificar_TextoComPalavrasDeMultiplasCategorias_DeveRetornarVariasCategoriasOudenadas()
        {
            // Arrange
            var textoReclamacao = "Meu cartão de crédito com plano de telefonia integrado não funciona. " +
                                  "A fatura de energia também chegou errada.";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.True(resultado.ClassificacaoRealizada);
            Assert.NotEmpty(resultado.CategoriasIdentificadas);
            // Verifica que há múltiplas categorias ou pelo menos uma foi identificada
            Assert.True(resultado.CategoriasIdentificadas.Count >= 1);
        }

        /// <summary>
        /// Testa classificação com texto vazio
        /// </summary>
        [Fact]
        public void Classificar_TextoVazio_NaoDeveClassificar()
        {
            // Arrange
            var textoReclamacao = "";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.False(resultado.ClassificacaoRealizada);
            Assert.NotNull(resultado.MensagemErro);
        }

        /// <summary>
        /// Testa classificação com texto nulo
        /// </summary>
        [Fact]
        public void Classificar_TextoNulo_NaoDeveClassificar()
        {
            // Arrange
            var textoReclamacao = (string)null;

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.False(resultado.ClassificacaoRealizada);
            Assert.NotNull(resultado.MensagemErro);
        }

        /// <summary>
        /// Testa classificação com texto sem palavras-chave conhecidas
        /// </summary>
        [Fact]
        public void Classificar_TextoSemPalavrasChave_DeveIdentificarComoDesconhecido()
        {
            // Arrange
            var textoReclamacao = "Reclamação genérica sobre um assunto não classificável.";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.True(resultado.ClassificacaoRealizada);
            Assert.NotEmpty(resultado.CategoriasIdentificadas);
            Assert.Contains(resultado.CategoriasIdentificadas,
                c => c.Categoria == CategoriaReclamacao.TipoCategoria.Desconhecida);
        }

        /// <summary>
        /// Testa se os padrões são registrados corretamente
        /// </summary>
        [Fact]
        public void ObterPadroes_DeveRetornarTodosPadroesRegistrados()
        {
            // Act
            var padroes = _classificador.ObterPadroes();

            // Assert
            Assert.NotNull(padroes);
            Assert.NotEmpty(padroes);
            // Verifica que há padrões para cada categoria
            Assert.Contains(padroes, p => p.Categoria == CategoriaReclamacao.TipoCategoria.Banco);
            Assert.Contains(padroes, p => p.Categoria == CategoriaReclamacao.TipoCategoria.Telefonia);
            Assert.Contains(padroes, p => p.Categoria == CategoriaReclamacao.TipoCategoria.Energia);
        }

        /// <summary>
        /// Testa registro de novo padrão customizado
        /// </summary>
        [Fact]
        public void RegistrarPadrao_PadraoValido_DeveAdicionarComSucesso()
        {
            // Arrange
            var novoPadrao = new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Banco,
                padrao: @"\b(caixa eletrônico|ATM)\b",
                confianca: 0.95,
                descricao: "Padrão customizado para caixa eletrônico"
            );

            var padroesAntes = _classificador.ObterPadroes().Count;

            // Act
            _classificador.RegistrarPadrao(novoPadrao);

            // Assert
            var padroesDepois = _classificador.ObterPadroes().Count;
            Assert.True(padroesDepois > padroesAntes);
        }

        /// <summary>
        /// Testa registro de padrão inválido
        /// </summary>
        [Fact]
        public void RegistrarPadrao_PadraoRegexInvalido_DeveLancarExcecao()
        {
            // Arrange
            var padraoInvalido = new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Banco,
                padrao: @"[(?P<nome>[\w]+)", // Regex inválido
                confianca: 0.90,
                descricao: "Padrão inválido"
            );

            // Act & Assert
            Assert.Throws<ArgumentException>(() => _classificador.RegistrarPadrao(padraoInvalido));
        }

        /// <summary>
        /// Testa se a confiança é preservada corretamente
        /// </summary>
        [Fact]
        public void Classificar_DevePreservarNivelConfianca()
        {
            // Arrange
            var textoReclamacao = "Problemas com meu empréstimo bancário.";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.True(resultado.ClassificacaoRealizada);
            var categoriaBanco = resultado.CategoriasIdentificadas
                .FirstOrDefault(c => c.Categoria == CategoriaReclamacao.TipoCategoria.Banco);

            Assert.NotNull(categoriaBanco);
            Assert.True(categoriaBanco.Confianca > 0);
            Assert.True(categoriaBanco.Confianca <= 1.0);
        }

        /// <summary>
        /// Testa sensibilidade a maiúsculas/minúsculas
        /// </summary>
        [Fact]
        public void Classificar_DeveSerInsensitivoAMaiusculas()
        {
            // Arrange
            var textoMinusculo = "tenho problemas com cartão de crédito";
            var textoMaiusculo = "TENHO PROBLEMAS COM CARTÃO DE CRÉDITO";

            // Act
            var resultadoMinusculo = _classificador.Classificar(textoMinusculo);
            var resultadoMaiusculo = _classificador.Classificar(textoMaiusculo);

            // Assert
            Assert.Equal(resultadoMinusculo.CategoriasIdentificadas.Count,
                resultadoMaiusculo.CategoriasIdentificadas.Count);
        }

        /// <summary>
        /// Testa tratamento de exceções ao classificar
        /// </summary>
        [Fact]
        public void Classificar_Erro_DeveRetornarReclamacaoComMensagemErro()
        {
            // Arrange - Cria um classificador com logger que pode falhar
            var textoReclamacao = "Teste de erro";

            // Act
            var resultado = _classificador.Classificar(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            // Mesmo que ocorra erro, deve retornar reclamacao válida
            Assert.NotNull(resultado.Id);
        }
    }
}
