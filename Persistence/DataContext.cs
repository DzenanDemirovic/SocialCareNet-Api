using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Domain.Entities;
using Persistence.Configurations;
using System.Text.RegularExpressions;
using Domain;


namespace Persistence
{

    public sealed class DataContext(DbContextOptions options) : IdentityDbContext<
         Account,
         AccountRole,
         string,
         IdentityUserClaim<string>, // TUserClaim
         AccountIdentityUserRole, // TUserRole,
         IdentityUserLogin<string>, // TUserLogin
         IdentityRoleClaim<string>, // TRoleClaim
         IdentityUserToken<string> // TUserToken
     >(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Account>().ToTable("AspNetUsers");
            modelBuilder.Entity<AccountIdentityUserRole>().ToTable("AspNetUserRoles");
            modelBuilder.Entity<AccountRole>().ToTable("AspNetRoles");
            modelBuilder.Entity<AccountIdentityUserRole>()
                .HasOne(p => p.User)
                .WithMany(b => b.Roles)
                .HasForeignKey(p => p.UserId);

            modelBuilder.Entity<AccountIdentityUserRole>()
                .HasOne(x => x.Role)
                .WithMany(x => x.Roles)
                .HasForeignKey(p => p.RoleId);

            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new OrganisationConfiguration());
            modelBuilder.ApplyConfiguration(new AccountConfiguration());
            modelBuilder.ApplyConfiguration(new UserRoleConfiguration());
            modelBuilder.ApplyConfiguration(new SocialCarePostConfiguration());
            modelBuilder.ApplyConfiguration(new ApplicationConfiguration());
            

        }

        public DbSet<Organisation> Organisations { get; set; }
        public DbSet<SocialCarePost> SocialCarePosts { get; set; }
        public DbSet<Application> Applications { get; set; }
        
    }
}
