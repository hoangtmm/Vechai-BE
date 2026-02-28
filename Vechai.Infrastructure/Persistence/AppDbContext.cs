using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Vechai.Infrastructure.Persistence.Models;

namespace Vechai.Infrastructure.Persistence;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<booking> bookings { get; set; }

    public virtual DbSet<booking_photo> booking_photos { get; set; }

    public virtual DbSet<booking_status_history> booking_status_histories { get; set; }

    public virtual DbSet<category> categories { get; set; }

    public virtual DbSet<listing> listings { get; set; }

    public virtual DbSet<listing_photo> listing_photos { get; set; }

    public virtual DbSet<offer> offers { get; set; }

    public virtual DbSet<price_quote> price_quotes { get; set; }

    public virtual DbSet<refresh_token> refresh_tokens { get; set; }

    public virtual DbSet<user> users { get; set; }

    public virtual DbSet<user_identity> user_identities { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasPostgresEnum("auth_provider", new[] { "google", "phone_password" })
            .HasPostgresEnum("booking_status", new[] { "new", "confirmed", "on_the_way", "done", "cancelled" })
            .HasPostgresEnum("listing_status", new[] { "open", "scheduled", "done", "cancelled" })
            .HasPostgresEnum("offer_status", new[] { "pending", "accepted", "rejected", "cancelled" })
            .HasPostgresEnum("user_role", new[] { "seller", "collector", "admin" })
            .HasPostgresExtension("citext")
            .HasPostgresExtension("pgcrypto");

        modelBuilder.Entity<booking>(entity =>
        {
            entity.HasKey(e => e.id).HasName("bookings_pkey");

            entity.HasIndex(e => e.public_code, "bookings_public_code_key").IsUnique();

            entity.HasIndex(e => e.category_id, "idx_bookings_category");

            entity.HasIndex(e => e.assigned_collector_id, "idx_bookings_collector");

            entity.HasIndex(e => e.customer_user_id, "idx_bookings_customer_user");

            entity.HasIndex(e => new { e.customer_phone, e.created_at }, "idx_bookings_phone_created").IsDescending(false, true);

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.estimated_weight_kg).HasPrecision(10, 2);
            entity.Property(e => e.final_price_vnd).HasPrecision(14);
            entity.Property(e => e.final_weight_kg).HasPrecision(10, 2);
            entity.Property(e => e.latitude).HasPrecision(9, 6);
            entity.Property(e => e.longitude).HasPrecision(9, 6);
            entity.Property(e => e.public_code).HasDefaultValueSql("gen_public_code('B'::text)");
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.assigned_collector).WithMany(p => p.bookingassigned_collectors)
                .HasForeignKey(d => d.assigned_collector_id)
                .HasConstraintName("bookings_assigned_collector_id_fkey");

            entity.HasOne(d => d.category).WithMany(p => p.bookings)
                .HasForeignKey(d => d.category_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("bookings_category_id_fkey");

            entity.HasOne(d => d.customer_user).WithMany(p => p.bookingcustomer_users)
                .HasForeignKey(d => d.customer_user_id)
                .HasConstraintName("bookings_customer_user_id_fkey");
        });

        modelBuilder.Entity<booking_photo>(entity =>
        {
            entity.HasKey(e => e.id).HasName("booking_photos_pkey");

            entity.HasIndex(e => e.booking_id, "idx_booking_photos_booking");

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.sort_order).HasDefaultValue((short)0);

            entity.HasOne(d => d.booking).WithMany(p => p.booking_photos)
                .HasForeignKey(d => d.booking_id)
                .HasConstraintName("booking_photos_booking_id_fkey");
        });

        modelBuilder.Entity<booking_status_history>(entity =>
        {
            entity.HasKey(e => e.id).HasName("booking_status_history_pkey");

            entity.ToTable("booking_status_history");

            entity.HasIndex(e => new { e.booking_id, e.created_at }, "idx_booking_history_booking").IsDescending(false, true);

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.booking).WithMany(p => p.booking_status_histories)
                .HasForeignKey(d => d.booking_id)
                .HasConstraintName("booking_status_history_booking_id_fkey");

            entity.HasOne(d => d.changed_byNavigation).WithMany(p => p.booking_status_histories)
                .HasForeignKey(d => d.changed_by)
                .HasConstraintName("booking_status_history_changed_by_fkey");
        });

        modelBuilder.Entity<category>(entity =>
        {
            entity.HasKey(e => e.id).HasName("categories_pkey");

            entity.HasIndex(e => e.name, "categories_name_key").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.sort_order).HasDefaultValue((short)0);
        });

        modelBuilder.Entity<listing>(entity =>
        {
            entity.HasKey(e => e.id).HasName("listings_pkey");

            entity.HasIndex(e => e.category_id, "idx_listings_category");

            entity.HasIndex(e => e.seller_id, "idx_listings_seller");

            entity.HasIndex(e => e.public_code, "listings_public_code_key").IsUnique();

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.desired_price_vnd).HasPrecision(14);
            entity.Property(e => e.estimated_weight_kg).HasPrecision(10, 2);
            entity.Property(e => e.latitude).HasPrecision(9, 6);
            entity.Property(e => e.longitude).HasPrecision(9, 6);
            entity.Property(e => e.public_code).HasDefaultValueSql("gen_public_code('L'::text)");
            entity.Property(e => e.status)
                .HasColumnType("listing_status")
                .HasDefaultValueSql("'open'::listing_status");
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.category).WithMany(p => p.listings)
                .HasForeignKey(d => d.category_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("listings_category_id_fkey");

            entity.HasOne(d => d.seller).WithMany(p => p.listings)
                .HasForeignKey(d => d.seller_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("listings_seller_id_fkey");
        });

        modelBuilder.Entity<listing_photo>(entity =>
        {
            entity.HasKey(e => e.id).HasName("listing_photos_pkey");

            entity.HasIndex(e => e.listing_id, "idx_listing_photos_listing");

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.sort_order).HasDefaultValue((short)0);

            entity.HasOne(d => d.listing).WithMany(p => p.listing_photos)
                .HasForeignKey(d => d.listing_id)
                .HasConstraintName("listing_photos_listing_id_fkey");
        });

        modelBuilder.Entity<offer>(entity =>
        {
            entity.HasKey(e => e.id).HasName("offers_pkey");

            entity.HasIndex(e => e.collector_id, "idx_offers_collector");

            entity.HasIndex(e => new { e.listing_id, e.collector_id }, "uq_offer_unique_per_collector").IsUnique();

            entity.HasIndex(e => e.listing_id, "uq_one_accepted_offer_per_listing")
                .IsUnique()
                .HasFilter("(status = 'accepted'::offer_status)");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.price_vnd).HasPrecision(14);
            entity.Property(e => e.status)
                .HasColumnType("offer_status")
                .HasDefaultValueSql("'pending'::offer_status");
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.collector).WithMany(p => p.offers)
                .HasForeignKey(d => d.collector_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("offers_collector_id_fkey");

            entity.HasOne(d => d.listing).WithMany(p => p.offers)
                .HasForeignKey(d => d.listing_id)
                .HasConstraintName("offers_listing_id_fkey");
        });

        modelBuilder.Entity<price_quote>(entity =>
        {
            entity.HasKey(e => e.id).HasName("price_quotes_pkey");

            entity.HasIndex(e => e.effective_date, "idx_price_quotes_date").IsDescending();

            entity.HasIndex(e => new { e.category_id, e.city, e.effective_date }, "uq_price_per_day").IsUnique();

            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.effective_date).HasDefaultValueSql("CURRENT_DATE");
            entity.Property(e => e.price_max_vnd).HasPrecision(14);
            entity.Property(e => e.price_min_vnd).HasPrecision(14);
            entity.Property(e => e.unit).HasDefaultValueSql("'kg'::text");

            entity.HasOne(d => d.category).WithMany(p => p.price_quotes)
                .HasForeignKey(d => d.category_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("price_quotes_category_id_fkey");
        });

        modelBuilder.Entity<refresh_token>(entity =>
        {
            entity.HasKey(e => e.id).HasName("refresh_tokens_pkey");

            entity.HasIndex(e => e.token, "uq_refresh_tokens_token").IsUnique();

            entity.HasIndex(e => e.user_id, "idx_refresh_tokens_user");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_revoked).HasDefaultValue(false);

            entity.HasOne(d => d.user).WithMany()
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("refresh_tokens_user_id_fkey");
        });

        modelBuilder.Entity<user>(entity =>
        {
            entity.HasKey(e => e.id).HasName("users_pkey");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.is_active).HasDefaultValue(true);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");
        });

        modelBuilder.Entity<user_identity>(entity =>
        {
            entity.HasKey(e => e.id).HasName("user_identities_pkey");

            entity.HasIndex(e => e.user_id, "idx_identity_user");

            entity.HasIndex(e => e.email, "uq_identity_email")
                .IsUnique()
                .HasFilter("(email IS NOT NULL)");

            entity.HasIndex(e => e.phone, "uq_identity_phone")
                .IsUnique()
                .HasFilter("(phone IS NOT NULL)");

            entity.Property(e => e.id).HasDefaultValueSql("gen_random_uuid()");
            entity.Property(e => e.created_at).HasDefaultValueSql("now()");
            entity.Property(e => e.email).HasColumnType("citext");
            entity.Property(e => e.is_primary).HasDefaultValue(true);
            entity.Property(e => e.updated_at).HasDefaultValueSql("now()");

            entity.HasOne(d => d.user).WithMany(p => p.user_identities)
                .HasForeignKey(d => d.user_id)
                .HasConstraintName("user_identities_user_id_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
