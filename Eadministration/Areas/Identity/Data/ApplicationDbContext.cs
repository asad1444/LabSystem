using Eadministration.Areas.Identity.Data;
using Eadministration.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Eadministration.Areas.Identity.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Lab> Labs { get; set; }
    public DbSet<Equipment> Equipment { get; set; }
   public DbSet<Compleen> Compleens { get; set; } 
    public DbSet<LabRequest> LabRequests { get; set; }
    public DbSet<Department> Departments  { get; set; }
    public DbSet<Software> Softwares { get; set; }
    public DbSet<LabAssignment> LabAssignments { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Equipment>()
            .HasOne(e => e.Lab) // Equipment has one Lab
            .WithMany(l => l.Equipments) // Lab has many Equipments
            .HasForeignKey(e => e.LabId);
    }
}
