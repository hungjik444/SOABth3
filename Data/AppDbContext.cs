using Bth3.models;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

namespace Bth3.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Product> Products { get; set; }
    }
}
