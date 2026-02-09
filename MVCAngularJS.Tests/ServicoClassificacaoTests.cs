using System;
using System.Threading.Tasks;
using Xunit;
using Moq;
using Microsoft.Extensions.Logging;
using MVCAngularJS.Entidade;
using MVCAngularJS.Aplicacao;
using MVCAngularJS.Dominio;

namespace MVCAngularJS.Tests
{
    /// <summary>
    /// Testes unitários para o ServicoClassificacao
    /// </summary>
    public class ServicoClassificacaoTests
    {
        private readonly Mock<IClassificadorReclamacao> _classificadorMock;
        private readonly Mock<IRepositorioReclamacao> _repositorioMock;
        private readonly Mock<ILogger<ServicoClassificacao>> _loggerMock;
        private readonly ServicoClassificacao _servico;

        public ServicoClassificacaoTests()
        {
            _classificadorMock = new Mock<IClassificadorReclamacao>();
            _repositorioMock = new Mock<IRepositorioReclamacao>();
            _loggerMock = new Mock<ILogger<ServicoClassificacao>>();

            _servico = new ServicoClassificacao(
                _classificadorMock.Object,
                _repositorioMock.Object,
                _loggerMock.Object
            );
        }

        /// <summary>
        /// Testa classificação e persistência bem-sucedida
        /// </summary>
        [Fact]
        public async Task ClassificarEPersistirAsync_Sucesso_DeveRetornarReclamacaoClassificada()
        {
            // Arrange
            var textoReclamacao = "Problema com cartão de crédito";
            var reclamacaoEsperada = new Reclamacao
            {
                Id = Guid.NewGuid().ToString(),
                Texto = textoReclamacao,
                ClassificacaoRealizada = true,
                CategoriasIdentificadas = new System.Collections.Generic.List<CategoriaReclamacao>
                {
                    new CategoriaReclamacao(CategoriaReclamacao.TipoCategoria.Banco, 0.85, "cartão", "cartão")
                }
            };

            _classificadorMock
                .Setup(c => c.Classificar(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(reclamacaoEsperada);

            _repositorioMock
                .Setup(r => r.SalvarAsync(It.IsAny<Reclamacao>()))
                .ReturnsAsync(true);

            // Act
            var resultado = await _servico.ClassificarEPersistirAsync(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.True(resultado.ClassificacaoRealizada);
            Assert.NotEmpty(resultado.CategoriasIdentificadas);

            _classificadorMock.Verify(
                c => c.Classificar(textoReclamacao, null),
                Times.Once);

            _repositorioMock.Verify(
                r => r.SalvarAsync(It.IsAny<Reclamacao>()),
                Times.Once);
        }

        /// <summary>
        /// Testa persistência falhada
        /// </summary>
        [Fact]
        public async Task ClassificarEPersistirAsync_PersistenciaFalha_DeveRetornarComErro()
        {
            // Arrange
            var textoReclamacao = "Reclamação teste";
            var reclamacao = new Reclamacao
            {
                Id = Guid.NewGuid().ToString(),
                Texto = textoReclamacao,
                ClassificacaoRealizada = true
            };

            _classificadorMock
                .Setup(c => c.Classificar(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(reclamacao);

            _repositorioMock
                .Setup(r => r.SalvarAsync(It.IsAny<Reclamacao>()))
                .ReturnsAsync(false); // Simula falha na persistência

            // Act
            var resultado = await _servico.ClassificarEPersistirAsync(textoReclamacao);

            // Assert
            Assert.NotNull(resultado);
            Assert.NotNull(resultado.MensagemErro);
            Assert.Contains("banco de dados", resultado.MensagemErro.ToLower());
        }

        /// <summary>
        /// Testa classificação com texto vazio
        /// </summary>
        [Fact]
        public async Task ClassificarEPersistirAsync_TextoVazio_DeveLancarExcecao()
        {
            // Arrange
            var textoVazio = "";

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(
                async () => await _servico.ClassificarEPersistirAsync(textoVazio));
        }

        /// <summary>
        /// Testa obtenção de reclamação existente
        /// </summary>
        [Fact]
        public async Task ObterReclamacaoAsync_ReclamacaoExistente_DeveRetornarReclamacao()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();
            var reclamacaoEsperada = new Reclamacao
            {
                Id = id,
                Texto = "Reclamação teste",
                ClassificacaoRealizada = true
            };

            _repositorioMock
                .Setup(r => r.ObterAsync(id))
                .ReturnsAsync(reclamacaoEsperada);

            // Act
            var resultado = await _servico.ObterReclamacaoAsync(id);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(id, resultado.Id);
            Assert.Equal("Reclamação teste", resultado.Texto);

            _repositorioMock.Verify(r => r.ObterAsync(id), Times.Once);
        }

        /// <summary>
        /// Testa obtenção de reclamação inexistente
        /// </summary>
        [Fact]
        public async Task ObterReclamacaoAsync_ReclamacaoInexistente_DeveRetornarNulo()
        {
            // Arrange
            var id = Guid.NewGuid().ToString();

            _repositorioMock
                .Setup(r => r.ObterAsync(id))
                .ReturnsAsync((Reclamacao)null);

            // Act
            var resultado = await _servico.ObterReclamacaoAsync(id);

            // Assert
            Assert.Null(resultado);
        }

        /// <summary>
        /// Testa com documento de origem
        /// </summary>
        [Fact]
        public async Task ClassificarEPersistirAsync_ComDocumentoOrigem_DevePassarDocumentoAoClassificador()
        {
            // Arrange
            var textoReclamacao = "Reclamação teste";
            var documentoOrigem = "doc_12345";
            var reclamacao = new Reclamacao
            {
                Id = Guid.NewGuid().ToString(),
                Texto = textoReclamacao,
                DocumentoOrigem = documentoOrigem,
                ClassificacaoRealizada = true
            };

            _classificadorMock
                .Setup(c => c.Classificar(textoReclamacao, documentoOrigem))
                .Returns(reclamacao);

            _repositorioMock
                .Setup(r => r.SalvarAsync(It.IsAny<Reclamacao>()))
                .ReturnsAsync(true);

            // Act
            var resultado = await _servico.ClassificarEPersistirAsync(textoReclamacao, documentoOrigem);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(documentoOrigem, resultado.DocumentoOrigem);

            _classificadorMock.Verify(
                c => c.Classificar(textoReclamacao, documentoOrigem),
                Times.Once);
        }
    }
}
