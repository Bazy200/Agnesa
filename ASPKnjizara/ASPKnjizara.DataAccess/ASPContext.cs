using ASPKnjizara.DataAccess.Configurations;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace ASPKnjizara.DataAccess
{
    public class ASPContext : DbContext
    {
        private string _connString;

        public ASPContext(string connString)
        {
            _connString = connString;
        }

        public ASPContext()
        {
            _connString = "Data Source=DESKTOP-V4S0QS8\\SQLEXPRESS;Initial Catalog=asp-knjizara;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(_connString).UseLazyLoadingProxies();
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(ASPContext).Assembly);

            modelBuilder.Entity<UserUseCase>()
                .HasKey(x => new { x.UserId, x.UseCaseId });

            base.OnModelCreating(modelBuilder);
        }

        public DbSet<Book> Books { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Autor> Authors { get; set; }
        public DbSet<Publisher> Publishers { get; set; }
        public DbSet<Price> Prices { get; set; }
        public DbSet<Discount> Discounts { get; set; }
        public DbSet<DiscountName> DiscountNames { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<Status> Statuses { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserUseCase> UserUseCases { get; set; }
        public DbSet<AuthToken> AuthTokens { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<UseCase> UseCases { get; set; }
        public DbSet<RoleUseCase> RoleUseCases { get; set; }
    }
}
