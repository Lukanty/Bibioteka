using App.Data.Seed;
using App.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace App.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<App.Models.Ksiazka> Ksiazka { get; set; } = default!;
    public DbSet<App.Models.Autor> Autor { get; set; } = default!;
 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        
        modelBuilder.Entity<Autor>()
            .HasMany(e => e.Ksiazkas)
            .WithOne(e => e.Autor)
            .HasForeignKey(e => e.AutorId)
            .HasPrincipalKey(e => e.Id);

        
        
        
        //modelBuilder.Entity<Ksiazka>()
            //.HasOne(e => e.Autor)
            //.WithMany()
            //.OnDelete(DeleteBehavior.Restrict);

        








        
        modelBuilder.SeedAutor();
        modelBuilder.SeedKsiazka();
        modelBuilder.SeedRole();

    }
}
