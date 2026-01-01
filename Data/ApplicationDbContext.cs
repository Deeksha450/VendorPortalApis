using IdentityService.Models;
using IdentityService.Models.Login;
using IdentityService.Models.Menus;
using IdentityService.Models.Supplier;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
        
    }

    public DbSet<Menu> Menus { get; set; }
    public DbSet<Submenu> SubMenus { get; set; }
    public DbSet<Security> Security { get; set; }
    public DbSet<IdentityUserRole<string>> UserRoles { get; set; }
    public DbSet<UserInfo> UserInfo { get; set; }
    public DbSet<VerifyOtpRequest> UserLoginOtps { get; set; }
    public DbSet<BasicDetails> BasicDetails {  get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<ApplicationUser>(b =>
        {
            b.Property(u => u.firstName).HasMaxLength(100);
            b.Property(u => u.lastName).HasMaxLength(100);
            b.Property(u => u.empCode).HasMaxLength(50);
        });
    }

}
