using Microsoft.EntityFrameworkCore;
using Poll.Api.Models;
using Poll.API.Models;

namespace Poll.API.Data;

public class PollDbContext(DbContextOptions<PollDbContext> options) : DbContext(options)
{
    // Define as "Tabelas"
    public DbSet<PollModel> Polls { get; set; }
    public DbSet<PollOption> PollOptions { get; set; }

    // Define a relação entre as tabelas
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<PollModel>()
            .HasMany(p => p.Options) // Uma Enquete tem muitas Opções
            .WithOne(o => o.Poll)     // Uma Opção pertence a uma Enquete
            .HasForeignKey(o => o.PollId);
    }
}