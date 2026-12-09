using Domain.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Infrastructure.Persistence.Context;

public class ApplicationDbContext : IdentityDbContext<User, Role, string, IdentityUserClaim<string>,
    UserRole, IdentityUserLogin<string>, IdentityRoleClaim<string>, IdentityUserToken<string>>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    //for identity
    public DbSet<User> User => Set<User>();
    public DbSet<Role> Role => Set<Role>();
    public DbSet<UserRole> UserRole => Set<UserRole>();
    public DbSet<Address> Address => Set<Address>();
    public DbSet<MemberUser> MemberUser => Set<MemberUser>();
    public DbSet<RaffleWinner> RaffleWinner => Set<RaffleWinner>();



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        //if is deleted equal true continue

        modelBuilder.Entity<Address>().HasQueryFilter(x => x.IsDelete == false);
        // All normal RaffleWinner queries return active rows only. Historical rows
        // remain in the database and can be accessed explicitly with IgnoreQueryFilters.
        modelBuilder.Entity<RaffleWinner>().HasQueryFilter(x => !x.Deleted);




    }
}
