//using System;
//using System.Collections.Generic;
//using JordanInsider.Models;
//using Microsoft.EntityFrameworkCore;

//namespace JordanInsider.Data;

//public partial class ApplicationDbContext : DbContext
//{
//    public ApplicationDbContext()
//    {
//    }

//    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
//        : base(options)
//    {
//    }

//    public virtual DbSet<BookingRequests> BookingRequests { get; set; }

//    public virtual DbSet<Destination> Destinations { get; set; }
//    public DbSet<Event> Events { get; set; }
//    public DbSet<EventSubscription> EventSubscriptions { get; set; }
//    public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }

//    public DbSet<Comment> Comments { get; set; }
//    public DbSet<CurrencyExchangeOffice> CurrencyExchangeOffices { get; set; }
//    public DbSet<GroupTravelOpportunity> GroupTravelOpportunities { get; set; }
//    public DbSet<GroupTravelBooking> GroupTravelBookings { get; set; }
//    public DbSet<RewardPointTransaction> RewardPointTransactions { get; set; }


//    public virtual DbSet<Driver> Drivers { get; set; }

//    public virtual DbSet<MatchSpot> MatchSpots { get; set; }

//    public virtual DbSet<MatchSpotFeature> MatchSpotFeatures { get; set; }

//    public virtual DbSet<Review> Reviews { get; set; }

//    public virtual DbSet<User> Users { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=DESKTOP-I4KGE6G;Database=JordanInsiderDB;Trusted_Connection=True;TrustServerCertificate=True");

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        modelBuilder.Entity<BookingRequests>(entity =>
//        {
//            entity.HasKey(e => e.BookingRequestId).HasName("PK__BookingR__68EDFCC7C0827235");

//            entity.HasIndex(e => e.DriverId, "IX_BookingRequests_DriverId");

//            entity.Property(e => e.ContactInfo).HasMaxLength(80);
//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");
//            entity.Property(e => e.CustomerName).HasMaxLength(120);
//            entity.Property(e => e.Notes).HasMaxLength(500);
//            entity.Property(e => e.PickupLocation).HasMaxLength(200);
//            entity.Property(e => e.Status)
//                .HasMaxLength(20)
//                .HasDefaultValue("Pending");
//            entity.Property(e => e.TripPrice).HasColumnType("decimal(10, 2)");
//            entity.Property(e => e.DepositAmount).HasColumnType("decimal(10, 2)");
//            entity.Property(e => e.DepositStatus).HasMaxLength(20).HasDefaultValue("Unpaid");
//            entity.Property(e => e.PaymentReference).HasMaxLength(120);
//            entity.Property(e => e.CancellationPolicy).HasMaxLength(300);
//            entity.Property(e => e.RefundStatus).HasMaxLength(30).HasDefaultValue("NotRequested");

//            entity.HasOne(d => d.Driver).WithMany(p => p.BookingRequests)
//                .HasForeignKey(d => d.DriverId)
//                .OnDelete(DeleteBehavior.ClientSetNull)
//                .HasConstraintName("FK_BookingRequests_Drivers");
//        });

//        modelBuilder.Entity<Destination>(entity =>
//        {
//            entity.HasKey(e => e.DestinationId).HasName("PK__Destinat__DB5FE4CCC96536E1");

//            entity.HasIndex(e => e.Category, "IX_Destinations_Category");

//            entity.Property(e => e.Category).HasMaxLength(30);
//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");
//            entity.Property(e => e.Description).HasMaxLength(1000);
//            entity.Property(e => e.ImageUrl).HasMaxLength(600);
//            entity.Property(e => e.Name).HasMaxLength(120);
//            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
//        });

//        modelBuilder.Entity<Driver>(entity =>
//        {
//            entity.HasKey(e => e.DriverId).HasName("PK__Drivers__F1B1CD04356E31D9");

//            entity.Property(e => e.Bio).HasMaxLength(800);
//            entity.Property(e => e.CarType).HasMaxLength(120);
//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");
//            entity.Property(e => e.FullName).HasMaxLength(120);
//            entity.Property(e => e.ImageUrl).HasMaxLength(600);
//            entity.Property(e => e.IsVerified).HasDefaultValue(true);
//            entity.Property(e => e.Languages).HasMaxLength(200);
//            entity.Property(e => e.Location).HasMaxLength(120);
//            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
//            entity.Property(e => e.StartingTripPrice).HasColumnType("decimal(10, 2)");
//                entity.Property(e => e.TripPrice).HasColumnType("decimal(10, 2)");
//        });

//        modelBuilder.Entity<MatchSpot>(entity =>
//        {
//            entity.HasKey(e => e.MatchSpotId).HasName("PK__MatchSpo__C307EEAEC29A5190");

//            entity.HasIndex(e => e.Type, "IX_MatchSpots_Type");

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");
//            entity.Property(e => e.ImageUrl).HasMaxLength(600);
//            entity.Property(e => e.Location).HasMaxLength(160);
//            entity.Property(e => e.Name).HasMaxLength(150);
//            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
//            entity.Property(e => e.Type).HasMaxLength(20);
//        });

//        modelBuilder.Entity<MatchSpotFeature>(entity =>
//        {
//            entity.HasKey(e => e.MatchSpotFeatureId).HasName("PK__MatchSpo__E4508CDB220440A3");

//            entity.Property(e => e.FeatureText).HasMaxLength(80);

//            entity.HasOne(d => d.MatchSpot).WithMany(p => p.MatchSpotFeatures)
//                .HasForeignKey(d => d.MatchSpotId)
//                .HasConstraintName("FK_MatchSpotFeatures_MatchSpots");
//        });

//        modelBuilder.Entity<Review>(entity =>
//        {
//            entity.HasKey(e => e.ReviewId).HasName("PK__Reviews__74BC79CE7BB00996");

//            entity.HasIndex(e => e.LocationName, "IX_Reviews_LocationName");

//            entity.Property(e => e.CreatedAt)
//                .HasPrecision(0)
//                .HasDefaultValueSql("(sysutcdatetime())");
//            entity.Property(e => e.ImageUrl).HasMaxLength(600);
//            entity.Property(e => e.IsRecommended).HasDefaultValue(true);
//            entity.Property(e => e.LocationName).HasMaxLength(160);
//            entity.Property(e => e.ReviewDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
//            entity.Property(e => e.ReviewText).HasMaxLength(1200);
//            entity.Property(e => e.UserName).HasMaxLength(120);

//            entity.HasOne(r => r.User)
//    .WithMany(u => u.Reviews)
//    .HasForeignKey(r => r.UserId)
//    .OnDelete(DeleteBehavior.SetNull);


//        });

//        modelBuilder.Entity<Comment>(entity =>
//        {
//            entity.Property(e => e.UserName).HasMaxLength(120);
//            entity.Property(e => e.Text).HasMaxLength(1200);
//            entity.Property(e => e.ImageUrl).HasMaxLength(600);
//            entity.Property(e => e.ModerationStatus).HasMaxLength(20).HasDefaultValue("Pending");
//            entity.Property(e => e.ModerationReason).HasMaxLength(250);
//            entity.Property(e => e.SourceIpHash).HasMaxLength(64);
//        });

//        modelBuilder.Entity<CurrencyExchangeOffice>(entity =>
//        {
//            entity.HasKey(e => e.CurrencyExchangeOfficeId);
//            entity.Property(e => e.Name).HasMaxLength(160);
//            entity.Property(e => e.Area).HasMaxLength(120);
//            entity.Property(e => e.Address).HasMaxLength(250);
//            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
//            entity.Property(e => e.WorkingHours).HasMaxLength(120);
//            entity.Property(e => e.BaseCurrency).HasMaxLength(10);
//            entity.Property(e => e.TargetCurrency).HasMaxLength(10);
//            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(10, 4)");
//            entity.Property(e => e.ReliabilityScore).HasColumnType("decimal(5, 2)");
//            entity.Property(e => e.RateSource).HasMaxLength(160);
//            entity.Property(e => e.PhoneNumber).HasMaxLength(40);
//            entity.Property(e => e.MapUrl).HasMaxLength(700);
//        });

//        modelBuilder.Entity<GroupTravelOpportunity>(entity =>
//        {
//            entity.HasKey(e => e.GroupTravelOpportunityId);
//            entity.Property(e => e.Title).HasMaxLength(180);
//            entity.Property(e => e.DestinationName).HasMaxLength(120);
//            entity.Property(e => e.Interests).HasMaxLength(250);
//            entity.Property(e => e.PricePerPerson).HasColumnType("decimal(10, 2)");
//            entity.Property(e => e.OrganizerName).HasMaxLength(140);
//            entity.Property(e => e.ContactInfo).HasMaxLength(120);
//            entity.Property(e => e.SourcePlatform).HasMaxLength(80);
//            entity.Property(e => e.SourceName).HasMaxLength(160);
//            entity.Property(e => e.SourceUrl).HasMaxLength(700);
//            entity.Property(e => e.PrivacyNote).HasMaxLength(300);
//            entity.Property(e => e.Status).HasMaxLength(30);
//        });

//        modelBuilder.Entity<GroupTravelBooking>(entity =>
//        {
//            entity.HasKey(e => e.GroupTravelBookingId);
//            entity.Property(e => e.TravelerName).HasMaxLength(120);
//            entity.Property(e => e.ContactInfo).HasMaxLength(120);
//            entity.Property(e => e.Status).HasMaxLength(30);

//            entity.HasOne(e => e.GroupTravelOpportunity)
//                .WithMany()
//                .HasForeignKey(e => e.GroupTravelOpportunityId)
//                .OnDelete(DeleteBehavior.Cascade);
//        });

//        modelBuilder.Entity<RewardPointTransaction>(entity =>
//        {
//            entity.HasKey(e => e.RewardPointTransactionId);
//            entity.Property(e => e.UserEmail).HasMaxLength(160);
//            entity.Property(e => e.UserName).HasMaxLength(120);
//            entity.Property(e => e.Reason).HasMaxLength(250);
//        });

//        base.OnModelCreating(modelBuilder);

//        modelBuilder.Entity<EventSubscription>()
//            .HasOne(s => s.Event)
//            .WithMany(e => e.Subscriptions)
//            .HasForeignKey(s => s.EventId);

//        OnModelCreatingPartial(modelBuilder);
//    }

//    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
//}
using System;
using System.Collections.Generic;
using JordanInsider.Models;
using Microsoft.EntityFrameworkCore;

namespace JordanInsider.Data;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<BookingRequests> BookingRequests { get; set; }

    public virtual DbSet<Destination> Destinations { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<EventSubscription> EventSubscriptions { get; set; }
    public DbSet<NewsletterSubscriber> NewsletterSubscribers { get; set; }

    public DbSet<Comment> Comments { get; set; }
    public DbSet<CurrencyExchangeOffice> CurrencyExchangeOffices { get; set; }
    public DbSet<GroupTravelOpportunity> GroupTravelOpportunities { get; set; }
    public DbSet<GroupTravelBooking> GroupTravelBookings { get; set; }
    public DbSet<RewardPointTransaction> RewardPointTransactions { get; set; }


    public virtual DbSet<Driver> Drivers { get; set; }

    public virtual DbSet<MatchSpot> MatchSpots { get; set; }

    public virtual DbSet<MatchSpotFeature> MatchSpotFeatures { get; set; }

    public virtual DbSet<Review> Reviews { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-I4KGE6G;Database=JordanInsiderDB;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BookingRequests>(entity =>
        {
            entity.HasKey(e => e.BookingRequestId).HasName("PK__BookingR__68EDFCC7C0827235");

            entity.HasIndex(e => e.DriverId, "IX_BookingRequests_DriverId");

            entity.Property(e => e.ContactInfo).HasMaxLength(80);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.CustomerName).HasMaxLength(120);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.PickupLocation).HasMaxLength(200);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TripPrice).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.PlatformCommission).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DepositAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.DepositStatus).HasMaxLength(20).HasDefaultValue("Unpaid");
            entity.Property(e => e.PaymentReference).HasMaxLength(120);
            entity.Property(e => e.CancellationPolicy).HasMaxLength(300);
            entity.Property(e => e.RefundStatus).HasMaxLength(30).HasDefaultValue("NotRequested");

            entity.HasOne(d => d.Driver).WithMany(p => p.BookingRequests)
                .HasForeignKey(d => d.DriverId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_BookingRequests_Drivers");
        });

        modelBuilder.Entity<Destination>(entity =>
        {
            entity.HasKey(e => e.DestinationId).HasName("PK__Destinat__DB5FE4CCC96536E1");

            entity.HasIndex(e => e.Category, "IX_Destinations_Category");

            entity.Property(e => e.Category).HasMaxLength(30);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.Description).HasMaxLength(1000);
            entity.Property(e => e.ImageUrl).HasMaxLength(600);
            entity.Property(e => e.Name).HasMaxLength(120);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
        });

        modelBuilder.Entity<Driver>(entity =>
        {
            entity.HasKey(e => e.DriverId).HasName("PK__Drivers__F1B1CD04356E31D9");

            entity.Property(e => e.Bio).HasMaxLength(800);
            entity.Property(e => e.CarType).HasMaxLength(120);
            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.FullName).HasMaxLength(120);
            entity.Property(e => e.ImageUrl).HasMaxLength(600);
            entity.Property(e => e.IsVerified).HasDefaultValue(true);
            entity.Property(e => e.Languages).HasMaxLength(200);
            entity.Property(e => e.Location).HasMaxLength(120);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.StartingTripPrice).HasColumnType("decimal(10, 2)");
        });

        modelBuilder.Entity<MatchSpot>(entity =>
        {
            entity.HasKey(e => e.MatchSpotId).HasName("PK__MatchSpo__C307EEAEC29A5190");

            entity.HasIndex(e => e.Type, "IX_MatchSpots_Type");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ImageUrl).HasMaxLength(600);
            entity.Property(e => e.Location).HasMaxLength(160);
            entity.Property(e => e.Name).HasMaxLength(150);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.Type).HasMaxLength(20);
        });

        modelBuilder.Entity<MatchSpotFeature>(entity =>
        {
            entity.HasKey(e => e.MatchSpotFeatureId).HasName("PK__MatchSpo__E4508CDB220440A3");

            entity.Property(e => e.FeatureText).HasMaxLength(80);

            entity.HasOne(d => d.MatchSpot).WithMany(p => p.MatchSpotFeatures)
                .HasForeignKey(d => d.MatchSpotId)
                .HasConstraintName("FK_MatchSpotFeatures_MatchSpots");
        });

        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId).HasName("PK__Reviews__74BC79CE7BB00996");

            entity.HasIndex(e => e.LocationName, "IX_Reviews_LocationName");

            entity.Property(e => e.CreatedAt)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())");
            entity.Property(e => e.ImageUrl).HasMaxLength(600);
            entity.Property(e => e.IsRecommended).HasDefaultValue(true);
            entity.Property(e => e.LocationName).HasMaxLength(160);
            entity.Property(e => e.ReviewDate).HasDefaultValueSql("(CONVERT([date],getdate()))");
            entity.Property(e => e.ReviewText).HasMaxLength(1200);
            entity.Property(e => e.UserName).HasMaxLength(120);

            entity.HasOne(r => r.User)
    .WithMany(u => u.Reviews)
    .HasForeignKey(r => r.UserId)
    .OnDelete(DeleteBehavior.SetNull);


        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.DestinationId, "IX_Comments_DestinationId");
            entity.HasIndex(e => e.EventId, "IX_Comments_EventId");
            entity.HasIndex(e => e.ModerationStatus, "IX_Comments_ModerationStatus");

            entity.Property(e => e.UserName).HasMaxLength(120);
            entity.Property(e => e.Text).HasMaxLength(1200);
            entity.Property(e => e.ImageUrl).HasMaxLength(600);
            entity.Property(e => e.ModerationStatus).HasMaxLength(20).HasDefaultValue("Pending");
            entity.Property(e => e.ModerationReason).HasMaxLength(250);
            entity.Property(e => e.SourceIpHash).HasMaxLength(64);

            entity.HasOne(e => e.Destination)
                .WithMany(d => d.Comments)
                .HasForeignKey(e => e.DestinationId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Comments_Destinations");

            entity.HasOne(e => e.Event)
                .WithMany(e => e.Comments)
                .HasForeignKey(e => e.EventId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_Comments_Events");
        });

        modelBuilder.Entity<CurrencyExchangeOffice>(entity =>
        {
            entity.HasKey(e => e.CurrencyExchangeOfficeId);
            entity.Property(e => e.Name).HasMaxLength(160);
            entity.Property(e => e.Area).HasMaxLength(120);
            entity.Property(e => e.Address).HasMaxLength(250);
            entity.Property(e => e.Rating).HasColumnType("decimal(3, 2)");
            entity.Property(e => e.WorkingHours).HasMaxLength(120);
            entity.Property(e => e.BaseCurrency).HasMaxLength(10);
            entity.Property(e => e.TargetCurrency).HasMaxLength(10);
            entity.Property(e => e.ExchangeRate).HasColumnType("decimal(10, 4)");
            entity.Property(e => e.ReliabilityScore).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.RateSource).HasMaxLength(160);
            entity.Property(e => e.PhoneNumber).HasMaxLength(40);
            entity.Property(e => e.MapUrl).HasMaxLength(700);
        });

        modelBuilder.Entity<GroupTravelOpportunity>(entity =>
        {
            entity.HasKey(e => e.GroupTravelOpportunityId);
            entity.Property(e => e.Title).HasMaxLength(180);
            entity.Property(e => e.DestinationName).HasMaxLength(120);
            entity.Property(e => e.Interests).HasMaxLength(250);
            entity.Property(e => e.Languages).HasMaxLength(160);
            entity.Property(e => e.PricePerPerson).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.OrganizerName).HasMaxLength(140);
            entity.Property(e => e.ContactInfo).HasMaxLength(120);
            entity.Property(e => e.SourcePlatform).HasMaxLength(80);
            entity.Property(e => e.SourceName).HasMaxLength(160);
            entity.Property(e => e.SourceUrl).HasMaxLength(700);
            entity.Property(e => e.PrivacyNote).HasMaxLength(300);
            entity.Property(e => e.Status).HasMaxLength(30);
            entity.Property(e => e.ImageUrl).HasMaxLength(700);
        });

        modelBuilder.Entity<GroupTravelBooking>(entity =>
        {
            entity.HasKey(e => e.GroupTravelBookingId);
            entity.HasIndex(e => e.GroupTravelOpportunityId, "IX_GroupTravelBookings_GroupTravelOpportunityId");
            entity.Property(e => e.TravelerName).HasMaxLength(120);
            entity.Property(e => e.ContactInfo).HasMaxLength(120);
            entity.Property(e => e.Status).HasMaxLength(30);

            entity.HasOne(e => e.GroupTravelOpportunity)
                .WithMany(e => e.Bookings)
                .HasForeignKey(e => e.GroupTravelOpportunityId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RewardPointTransaction>(entity =>
        {
            entity.HasKey(e => e.RewardPointTransactionId);
            entity.HasIndex(e => e.CommentId, "IX_RewardPointTransactions_CommentId");
            entity.HasIndex(e => e.UserEmail, "IX_RewardPointTransactions_UserEmail");
            entity.Property(e => e.UserEmail).HasMaxLength(160);
            entity.Property(e => e.UserName).HasMaxLength(120);
            entity.Property(e => e.Reason).HasMaxLength(250);

            entity.HasOne(e => e.Comment)
                .WithMany(c => c.RewardPointTransactions)
                .HasForeignKey(e => e.CommentId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_RewardPointTransactions_Comments");
        });

        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<EventSubscription>()
            .HasOne(s => s.Event)
            .WithMany(e => e.Subscriptions)
            .HasForeignKey(s => s.EventId);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
