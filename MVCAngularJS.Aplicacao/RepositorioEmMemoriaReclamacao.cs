using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MVCAngularJS.Entidade;
using Microsoft.Extensions.Logging;

namespace MVCAngularJS.Aplicacao
{
    /// <summary>
    /// Repositório em memória para uso em samples e testes locais.
    /// Não faz nenhuma chamada externa; persiste dados apenas durante a execução.
    /// </summary>
    public class RepositorioEmMemoriaReclamacao : IRepositorioReclamacao
    {
        private readonly ConcurrentDictionary<string, Reclamacao> _store = new ConcurrentDictionary<string, Reclamacao>();
        private readonly ILogger<RepositorioEmMemoriaReclamacao> _logger;

        public RepositorioEmMemoriaReclamacao(ILogger<RepositorioEmMemoriaReclamacao> logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public Task<bool> SalvarAsync(Reclamacao reclamacao)
        {
            if (reclamacao == null) throw new ArgumentNullException(nameof(reclamacao));

            reclamacao.DataCriacao = reclamacao.DataCriacao == default ? DateTime.UtcNow : reclamacao.DataCriacao;
            reclamacao.DataAtualizacao = DateTime.UtcNow;

            _store[reclamacao.Id] = reclamacao;
            _logger.LogInformation("Reclamação {0} salva em memória.", reclamacao.Id);

            return Task.FromResult(true);
        }

        public Task<Reclamacao?> ObterAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id inválido", nameof(id));

            _store.TryGetValue(id, out var reclamacao);
            return Task.FromResult<Reclamacao?>(reclamacao);
        }

        public Task<List<Reclamacao>> ListarPorCategoriaAsync(string categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria)) throw new ArgumentException("Categoria inválida", nameof(categoria));

            var lista = _store.Values
                .Where(r => r.CategoriasIdentificadas.Any(c => c.Categoria.ToString().Equals(categoria, StringComparison.OrdinalIgnoreCase)))
                .ToList();

            return Task.FromResult(lista);
        }

        public Task<bool> AtualizarAsync(Reclamacao reclamacao)
        {
            if (reclamacao == null) throw new ArgumentNullException(nameof(reclamacao));

            if (!_store.ContainsKey(reclamacao.Id)) return Task.FromResult(false);

            reclamacao.DataAtualizacao = DateTime.UtcNow;
            _store[reclamacao.Id] = reclamacao;
            return Task.FromResult(true);
        }

        public Task<bool> DeletarAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id inválido", nameof(id));

            var removed = _store.TryRemove(id, out _);
            return Task.FromResult(removed);
        }
    }
}
