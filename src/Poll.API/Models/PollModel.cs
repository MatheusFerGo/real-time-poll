using Poll.Api.Models;

namespace Poll.API.Models;

public class PollModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = string.Empty;
    public List<PollOption> Options { get; set; } = [];
}