using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Amazon.DynamoDBv2;
using MVCAngularJS.Aplicacao;
using MVCAngularJS.Dominio;
using MVCAngularJS.Entidade;

namespace MVCAngularJS.Exemplo
{
    /// <summary>
    /// Exemplos práticos de como usar a Lambda Classificadora
    /// </summary>
    class ExemploDeUso
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     Lambda Classificadora de Reclamações                ║");
            Console.WriteLine("║     Exemplos de Uso                                    ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

            // Configura injeção de dependência
            var services = new ServiceCollection();
            ConfigurarDependencias(services);
            var serviceProvider = services.BuildServiceProvider();

            // Exemplos de uso
            await ExemploClassificacaoSimples(serviceProvider);
            await ExemploMultiplasCategorias(serviceProvider);
            await ExemploTextoDesconhecido(serviceProvider);
            await ExemploComDocumentoOrigem(serviceProvider);
            await ExemploRegistroPadraoCustomizado(serviceProvider);

            Console.WriteLine("\n✅ Todos os exemplos foram executados com sucesso!");
            Console.ReadKey();
        }

        /// <summary>
        /// Exemplo 1: Classificação Simples - Uma Categoria
        /// </summary>
        private static async Task ExemploClassificacaoSimples(IServiceProvider serviceProvider)
        {
            Console.WriteLine("📌 EXEMPLO 1: Classificação Simples (Banco)\n");
            Console.WriteLine("─────────────────────────────────────────────────────────\n");

            var servico = serviceProvider.GetRequiredService<IServicoClassificacao>();

            var textoReclamacao = "Fui cobrado duas vezes no meu cartão de crédito. " +
                                  "Por favor, devolvam esse débito indevido!";

            Console.WriteLine($"📝 Texto: \"{textoReclamacao}\"\n");

            var resultado = await servico.ClassificarEPersistirAsync(
                textoReclamacao: textoReclamacao,
                documentoOrigem: "email_cliente_001.txt"
            );

            ExibirResultado(resultado);

            Console.WriteLine();
        }

        /// <summary>
        /// Exemplo 2: Múltiplas Categorias
        /// </summary>
        private static async Task ExemploMultiplasCategorias(IServiceProvider serviceProvider)
        {
            Console.WriteLine("📌 EXEMPLO 2: Múltiplas Categorias\n");
            Console.WriteLine("─────────────────────────────────────────────────────────\n");

            var servico = serviceProvider.GetRequiredService<IServicoClassificacao>();

            var textoReclamacao = "Tenho um cartão de crédito com plano de celular integrado " +
                                  "que não está funcionando. A fatura de energia também veio errada " +
                                  "no mês passado.";

            Console.WriteLine($"📝 Texto: \"{textoReclamacao}\"\n");

            var resultado = await servico.ClassificarEPersistirAsync(textoReclamacao);

            ExibirResultado(resultado);

            Console.WriteLine();
        }

        /// <summary>
        /// Exemplo 3: Texto Desconhecido
        /// </summary>
        private static async Task ExemploTextoDesconhecido(IServiceProvider serviceProvider)
        {
            Console.WriteLine("📌 EXEMPLO 3: Categoria Desconhecida\n");
            Console.WriteLine("─────────────────────────────────────────────────────────\n");

            var servico = serviceProvider.GetRequiredService<IServicoClassificacao>();

            var textoReclamacao = "Estou insatisfeito com a qualidade do atendimento recebido.";

            Console.WriteLine($"📝 Texto: \"{textoReclamacao}\"\n");

            var resultado = await servico.ClassificarEPersistirAsync(textoReclamacao);

            ExibirResultado(resultado);

            Console.WriteLine();
        }

        /// <summary>
        /// Exemplo 4: Com Documento de Origem
        /// </summary>
        private static async Task ExemploComDocumentoOrigem(IServiceProvider serviceProvider)
        {
            Console.WriteLine("📌 EXEMPLO 4: Com Documento de Origem\n");
            Console.WriteLine("─────────────────────────────────────────────────────────\n");

            var servico = serviceProvider.GetRequiredService<IServicoClassificacao>();

            var textoReclamacao = "O sinal da minha telefonia cai constantemente na minha região.";

            Console.WriteLine($"📝 Texto: \"{textoReclamacao}\"\n");
            Console.WriteLine("📄 Documento: relatorio_reclamacoes_202602.pdf\n");

            var resultado = await servico.ClassificarEPersistirAsync(
                textoReclamacao: textoReclamacao,
                documentoOrigem: "relatorio_reclamacoes_202602.pdf"
            );

            ExibirResultado(resultado);

            Console.WriteLine();
        }

        /// <summary>
        /// Exemplo 5: Registrar Padrão Customizado
        /// </summary>
        private static async Task ExemploRegistroPadraoCustomizado(IServiceProvider serviceProvider)
        {
            Console.WriteLine("📌 EXEMPLO 5: Padrão Customizado\n");
            Console.WriteLine("─────────────────────────────────────────────────────────\n");

            var classificador = serviceProvider.GetRequiredService<IClassificadorReclamacao>();

            Console.WriteLine("Registrando novo padrão para 'Caixa Eletrônico'...\n");

            var novoPadrao = new PadraoClassificacao(
                categoria: CategoriaReclamacao.TipoCategoria.Banco,
                padrao: @"\b(caixa eletrônico|ATM|auto-atendimento)\b",
                confianca: 0.95,
                descricao: "Padrão especializado para problemas com caixa eletrônico"
            );

            classificador.RegistrarPadrao(novoPadrao);

            Console.WriteLine("✅ Padrão registrado com sucesso!\n");

            var textoReclamacao = "O caixa eletrônico da agência não devolveu meu dinheiro.";

            Console.WriteLine($"📝 Teste do novo padrão: \"{textoReclamacao}\"\n");

            var resultado = classificador.Classificar(textoReclamacao);

            ExibirResultado(resultado);

            Console.WriteLine();
        }

        /// <summary>
        /// Exibe resultado formatado
        /// </summary>
        private static void ExibirResultado(Reclamacao reclamacao)
        {
            Console.WriteLine($"📋 Resultado:");
            Console.WriteLine($"   ├─ ID: {reclamacao.Id}");
            Console.WriteLine($"   ├─ Classificação Realizada: {(reclamacao.ClassificacaoRealizada ? "✅ Sim" : "❌ Não")}");

            if (!string.IsNullOrEmpty(reclamacao.MensagemErro))
            {
                Console.WriteLine($"   ├─ Erro: {reclamacao.MensagemErro}");
            }

            if (reclamacao.CategoriasIdentificadas.Any())
            {
                Console.WriteLine($"   └─ Categorias Encontradas: {reclamacao.CategoriasIdentificadas.Count}");

                for (int i = 0; i < reclamacao.CategoriasIdentificadas.Count; i++)
                {
                    var categoria = reclamacao.CategoriasIdentificadas[i];
                    var isUltima = i == reclamacao.CategoriasIdentificadas.Count - 1;
                    var prefixo = isUltima ? "       └─ " : "       ├─ ";

                    Console.WriteLine($"{prefixo}[{i + 1}] {categoria.Categoria}");
                    Console.WriteLine($"       │   ├─ Confiança: {categoria.Confianca:P0}");
                    Console.WriteLine($"       │   ├─ Padrão: {categoria.PadraoEncontrado}");
                    Console.WriteLine($"       │   └─ Encontrado: \"{categoria.TextoEncontrado}\"");
                }
            }

            Console.WriteLine();
        }

        /// <summary>
        /// Configura injeção de dependência
        /// </summary>
        private static void ConfigurarDependencias(IServiceCollection services)
        {
            // Registra o cliente DynamoDB
            services.AddSingleton<IAmazonDynamoDB>(provider =>
            {
                var config = new AmazonDynamoDBConfig
                {
                    RegionEndpoint = Amazon.RegionEndpoint.USEast1
                };

                return new AmazonDynamoDBClient(config);
            });

            // Registra logging
            services.AddLogging(builder =>
            {
                builder.AddConsole();
                builder.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Information);
            });

            // Registra dependências
            services.AddScoped<IClassificadorReclamacao, ClassificadorReclamacao>();
            services.AddScoped<IRepositorioReclamacao, RepositorioEmMemoriaReclamacao>();
            services.AddScoped<IServicoClassificacao, ServicoClassificacao>();
        }
    }
}
