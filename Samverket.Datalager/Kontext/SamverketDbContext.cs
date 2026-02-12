using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Protocols;
using Samverket.Entitetslager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Configuration;

namespace Samverket.Datalager.Kontext;

public class SamverketDbContext : DbContext
{
    // Dina DbSet här - kopplade till modellerna i Samverket.Entitetslager
    public DbSet<Medlem> Medlemmar { get; set; }
    public DbSet<Personal> Personal { get; set; }
    public DbSet<Bokning> Bokningar { get; set; }
    public DbSet<Resurs> Resurser { get; set; }
    public DbSet<Utrustning> Utrustning { get; set; }

    // etc...

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string connString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        optionsBuilder.UseSqlServer(connString);
    }
}

   
