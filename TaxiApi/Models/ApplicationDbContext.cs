using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace TaxiApi.Models
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Ride> Rides => Set<Ride>();
        public DbSet<RevokedToken> RevokedTokens => Set<RevokedToken>();
    }
}
