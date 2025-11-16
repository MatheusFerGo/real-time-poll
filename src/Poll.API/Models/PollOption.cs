using System.Text.Json.Serialization;
using Poll.API.Models;

namespace Poll.Api.Models;

public class PollOption
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public int Score { get; set; } = 0;

    // Relação com a enquete (necessário para o EF Core)
    public Guid PollId { get; set; }

    [JsonIgnore] // Evita loops de referência ao retornar JSON
    public PollModel? Poll { get; set; }
}