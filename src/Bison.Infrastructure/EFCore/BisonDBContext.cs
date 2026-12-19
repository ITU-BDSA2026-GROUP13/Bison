namespace Bison.Infrastructure.EFCore;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Entities;

public class BisonDBContext : IdentityDbContext<Author>
{
    public DbSet<Author> Authors { get; set; }
    public DbSet<Post> Posts { get; set; }
    public DbSet<Observation> Observations { get; set; }
    public DbSet<Comment> Comments { get; set; }
    public DbSet<Proposal> Proposals { get; set; }
    public DbSet<Taxon> Taxons { get; set; }

    public BisonDBContext(DbContextOptions<BisonDBContext> options) : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Author>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.UserName).IsRequired();
            entity.Property(a => a.Email).IsRequired();
        });

        modelBuilder.Entity<Post>(entity =>
        {
            entity.UseTptMappingStrategy();
            entity.HasKey(p => p.PostId);
            entity.HasOne(p => p.Author).WithMany(a => a.Posts).HasForeignKey(p => p.AuthorId).OnDelete(DeleteBehavior.SetNull);
            entity.Property(p => p.Text).IsRequired().HasMaxLength(220);
            entity.Property(p => p.TimeStamp).IsRequired();
        });

        modelBuilder.Entity<Observation>(entity =>
        {
            entity.Property(o => o.Location).IsRequired(false);
            entity.HasOne(o => o.Taxon).WithMany().IsRequired();
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasOne(c => c.Observation).WithMany(o => o.Comments).HasForeignKey(c => c.ObservationPostId).OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Proposal>(entity =>
        {
            entity.HasOne(p => p.Observation).WithMany(o => o.Proposals).HasForeignKey(p => p.ObservationPostId).OnDelete(DeleteBehavior.SetNull);
            entity.HasOne(p => p.Taxon).WithMany().IsRequired();
        });

        modelBuilder.Entity<Taxon>(entity =>
        {
            entity.HasKey(t => t.TaxonId);
            entity.Property(t => t.dwc_TaxonID).IsRequired();
            entity.HasOne(t => t.Parent).WithMany(t => t.Children).IsRequired(false);
        });
    }
}