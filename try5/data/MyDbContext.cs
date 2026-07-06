using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using try4.Models;

namespace try4.data
{
    public class MyDbContext : IdentityDbContext<User, Microsoft.AspNetCore.Identity.IdentityRole<int>, int>
    {
        public DbSet<Trip> Trips { get; set; } = null!;
        public DbSet<Booking> Bookings { get; set; } = null!;
        public DbSet<Center> Centers { get; set; } = null!;
        public DbSet<Rout> Routs { get; set; } = null!;
        public DbSet<Search> Searches { get; set; } = null!;
        public MyDbContext() { }

        public MyDbContext(DbContextOptions<MyDbContext> options) : base(options) { }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // empty; configuration is done in Program.cs via DI
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Booking>(b =>
            { 
            b.Property(b => b.BookingId)
            .UseIdentityColumn(seed: 1, increment: 1);
             b.Property(b => b.BookingTime)
                .HasDefaultValueSql("CAST(GETDATE() AS TIME)");
                //.ValueGeneratedOnAdd();
            });
            modelBuilder.Entity<Center>(b =>
            {
                b.HasKey(c => c.CenterId);
                b.Property(c => c.Name).IsRequired().HasMaxLength(100);
            });

            modelBuilder.Entity<Rout>(b =>
            {
              
                b.HasKey(r => r.RouteId);

                b.Property(r => r.CenterAid).HasColumnName("CenterAId");
                b.Property(r => r.CenterBid).HasColumnName("CenterBId");

                b.HasOne(r => r.CenterA)
                 .WithMany(c => c.RouteCenterAs)
                 .HasForeignKey(r => r.CenterAid)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(r => r.CenterB)
                 .WithMany(c => c.RouteCenterBs)
                 .HasForeignKey(r => r.CenterBid)
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Trip>(b =>
            {
                b.HasKey(t => t.TripId);

                b.HasOne(t => t.Rout)
                 .WithMany(r => r.Trips)
                 .HasForeignKey(t => t.RouteId)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(t => t.FromCenter)
                 .WithMany(c => c.TripFromCenters)
                 .HasForeignKey(t => t.FromCenterId)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(t => t.ToCenter)
                 .WithMany(c => c.TripToCenters)
                 .HasForeignKey(t => t.ToCenterId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Search>(b =>
            {
                b.HasKey(s => s.SearchId);

                b.HasOne(s => s.User)
                 .WithMany(u => u.Searches)
                 .HasForeignKey(s => s.UserId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(s => s.FromCenter)
                 .WithMany()
                 .HasForeignKey(s => s.FromId)
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(s => s.ToCenter)
                 .WithMany()
                 .HasForeignKey(s => s.ToId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
            modelBuilder.Entity<Center>().HasData(
    new Center { CenterId = 1, Name = "العدوة" },
    new Center { CenterId = 2, Name = "مغاغة" },
    new Center { CenterId = 3, Name = "بني مزار" },
    new Center { CenterId = 4, Name = "مطاي" },
    new Center { CenterId = 5, Name = "سمالوط" },
    new Center { CenterId = 6, Name = "المنيا" },
    new Center { CenterId = 7, Name = "أبو قرقاص" },
    new Center { CenterId = 8, Name = "ملوي" },
    new Center { CenterId = 9, Name = "دير مواس" }
);
            modelBuilder.Entity<Rout>().HasData(

    // الطريق السريع
    new Rout { RouteId = 1, CenterAid = 1, CenterBid = 2, MinCenterId = 1, MaxCenterId = 2, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },
    new Rout { RouteId = 2, CenterAid = 2, CenterBid = 3, MinCenterId = 2, MaxCenterId = 3, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },
    new Rout { RouteId = 3, CenterAid = 3, CenterBid = 4, MinCenterId = 3, MaxCenterId = 4, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },
    new Rout { RouteId = 4, CenterAid = 4, CenterBid = 5, MinCenterId = 4, MaxCenterId = 5, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },
    new Rout { RouteId = 5, CenterAid = 5, CenterBid = 6, MinCenterId = 5, MaxCenterId = 6, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },
    new Rout { RouteId = 6, CenterAid = 6, CenterBid = 7, MinCenterId = 6, MaxCenterId = 7, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },
    new Rout { RouteId = 7, CenterAid = 7, CenterBid = 8, MinCenterId = 7, MaxCenterId = 8, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },
    new Rout { RouteId = 8, CenterAid = 8, CenterBid = 9, MinCenterId = 8, MaxCenterId = 9, DurationMinutes = 20, IsActive = true, RoadType = "Fast" },

    // الطريق الدائري
    new Rout { RouteId = 9, CenterAid = 1, CenterBid = 6, MinCenterId = 1, MaxCenterId = 6, DurationMinutes = 30, IsActive = true, RoadType = "Ring" },
    new Rout { RouteId = 10, CenterAid = 2, CenterBid = 6, MinCenterId = 2, MaxCenterId = 6, DurationMinutes = 30, IsActive = true, RoadType = "Ring" },
    new Rout { RouteId = 11, CenterAid = 3, CenterBid = 6, MinCenterId = 3, MaxCenterId = 6, DurationMinutes = 30, IsActive = true, RoadType = "Ring" },
    new Rout { RouteId = 12, CenterAid = 4, CenterBid = 6, MinCenterId = 4, MaxCenterId = 6, DurationMinutes = 30, IsActive = true, RoadType = "Ring" },
    new Rout { RouteId = 13, CenterAid = 6, CenterBid = 8, MinCenterId = 6, MaxCenterId = 8, DurationMinutes = 30, IsActive = true, RoadType = "Ring" },
    new Rout { RouteId = 14, CenterAid = 6, CenterBid = 9, MinCenterId = 6, MaxCenterId = 9, DurationMinutes = 30, IsActive = true, RoadType = "Ring" }
);
        }
    }

}
