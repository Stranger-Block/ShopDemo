using Microsoft.EntityFrameworkCore;
using ShopDemo.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopDemo.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<Product> Products => Set<Product>();

    }
}
