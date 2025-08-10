using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using EFDbFirstApporachExample.Migrations;
//using EFDbFirstApporachExample.Migrations

namespace EFDbFirstApporachExample.Models
{
    public class CompanyDBContext : DbContext
    {
        public CompanyDBContext(): base("MyConnectionString2")
        {
            Database.SetInitializer(new MigrateDatabaseToLatestVersion<CompanyDBContext, Configuration>());
        }

        public DbSet<Brand> Brands { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}