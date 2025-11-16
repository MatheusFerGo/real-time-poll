using Poll.API.Data;
using Microsoft.EntityFrameworkCore;
using Poll.API.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Adiciona serviços ao container (Injeção de Dependência)

// Registra o DbContext
builder.Services.AddDbContext<PollDbContext>(opt =>
    opt.UseInMemoryDatabase("PollDb")); // Usando o banco em memória

// Habilita os "Endpoints" da API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Para documentação (veremos depois)

var app = builder.Build();

// 2. Configura o pipeline de requisições HTTP

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// --- NOSSO PRIMEIRO ENDPOINT ---

// Mapeia um HTTP POST para "/api/polls"
app.MapPost("/api/polls", async (PollModel poll, PollDbContext db) =>
{
    // O 'poll' vem do corpo da requisição (JSON)
    // O 'db' vem da Injeção de Dependência (Passo 1)

    // Adiciona a enquete e suas opções ao contexto
    db.Polls.Add(poll);

    // Salva as mudanças no banco de dados
    await db.SaveChangesAsync();

    // Retorna um status 201 (Created) com a enquete salva
    return Results.Created($"/api/polls/{poll.Id}", poll);
});

// --- FIM DO ENDPOINT ---

app.Run();

// Expõe a classe 'Program' para nosso projeto de Teste
// (Isso é importante para o Passo 6)
public partial class Program { }