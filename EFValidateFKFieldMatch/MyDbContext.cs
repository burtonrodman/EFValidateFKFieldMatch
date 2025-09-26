using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFValidateFKFieldMatch;

public class MyDbContext : DbContext
{
    public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

    public DbSet<Design> Designs { get; set; }
    public DbSet<BlockDefinition> BlockDefinitions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(MyDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}

public class Design
{
    [Key]         // NOTE: MaxLength is NOT specified (though it should be) -- 
    public required string Name { get; set; }

    public virtual ICollection<BlockDefinition>? BlockDefinitions { get; set; }
}

public class BlockDefinition
{
    [Key]
    public int BlockDefinitionId { get; set; }

    [MaxLength(50)] // NOTE: max length IS specified
    public required string DesignName { get; set; }

    public virtual Design? Design { get; set; }
}

public class DesignConfiguration : IEntityTypeConfiguration<Design>
{
    public void Configure(EntityTypeBuilder<Design> builder)
    {
        builder.ToTable(nameof(MyDbContext.Designs));

        builder.HasData(
          new Design() { Name = "default" }
        );
    }
}

public class BlockDefinitionConfiguration : IEntityTypeConfiguration<BlockDefinition>
{
    public void Configure(EntityTypeBuilder<BlockDefinition> builder)
    {
        builder.ToTable(nameof(MyDbContext.BlockDefinitions));

        builder.Property(e => e.DesignName).HasDefaultValue("default");
    }
}