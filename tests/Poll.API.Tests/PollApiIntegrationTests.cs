using System.Net;
using System.Net.Http.Json; // Requer o pacote System.Net.Http.Json
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Poll.API.Data;
using Poll.API.Models;
using Xunit;

namespace Poll.API.Tests;

public class PollApiIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly string _dbName = $"TestDb_{Guid.NewGuid()}";

    // Construtor: Prepara o teste
    public PollApiIntegrationTests(WebApplicationFactory<Program> factory)
    {
        // Configura nossa fábrica de API para usar um
        // banco de dados EM MEMÓRIA *diferente* para cada teste.
        // Isso garante que os testes sejam isolados.
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // --- INÍCIO DA CORREÇÃO ---

                // 1. Encontra o registro de serviço original do DbContext
                var dbContextOptionsDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<PollDbContext>));

                // 2. Remove o registro original (que aponta para "PollDb")
                if (dbContextOptionsDescriptor != null)
                {
                    services.Remove(dbContextOptionsDescriptor);
                }

                // (Opcional, mas seguro) Remove a implementação do DbContext também
                var dbContextDescriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(PollDbContext));

                if (dbContextDescriptor != null)
                {
                    services.Remove(dbContextDescriptor);
                }

                // 3. Adiciona um NOVO DbContext em memória com um nome de banco único
                // Agora, tanto a API quanto o Teste usarão ESTE banco.
                services.AddDbContext<PollDbContext>(opt =>
                    opt.UseInMemoryDatabase(databaseName: _dbName));
                // --- FIM DA CORREÇÃO ---
            });
        });
    }

    // O Teste em si
    [Fact]
    public async Task PostPoll_WhenCalledWithValidPoll_ReturnsCreated()
    {
        // --- ARRANGE (Preparar) ---

        // 1. Cria um cliente HTTP que roda nossa API em memória
        var client = _factory.CreateClient();

        // 2. Prepara os dados que vamos enviar (o "Payload")
        var newPoll = new PollModel
        {
            Title = "Qual a melhor linguagem?",
            Options =
            [
                new() { Title = "C#" },
                new() { Title = "Python" }
            ]
        };

        // --- ACT (Agir) ---

        // 3. Envia o POST para nosso endpoint
        var response = await client.PostAsJsonAsync("/api/polls", newPoll);

        // --- ASSERT (Verificar) ---

        var pollFromResponse = await response.Content.ReadFromJsonAsync<PollModel>();
        Assert.NotNull(pollFromResponse);

        // --- ADICIONE ESTA LINHA DE DEBUG ---
        // Vamos provar que o ID está sendo lido corretamente da resposta.
        Assert.NotEqual(Guid.Empty, pollFromResponse.Id);
        // --- FIM DA LINHA DE DEBUG ---

        // 6. (A VERIFICAÇÃO MAIS IMPORTANTE)
        // Pega uma instância do DbContext...
        var scopeFactory = _factory.Server.Services.GetService<IServiceScopeFactory>();
        using var scope = scopeFactory.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<PollDbContext>();

        var pollInDb = await dbContext.Polls
            .Include(p => p.Options)
            .FirstOrDefaultAsync(p => p.Id == pollFromResponse.Id);

        Assert.NotNull(pollInDb);
        Assert.Equal("C#", pollInDb!.Options[0].Title);
    }
}