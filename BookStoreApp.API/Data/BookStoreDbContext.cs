using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace BookStoreApp.API.Data;

public partial class BookStoreDbContext : IdentityDbContext<ApiUser>
{
    public BookStoreDbContext()
    {
    }

    public BookStoreDbContext(DbContextOptions<BookStoreDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Author> Authors { get; set; }

    public virtual DbSet<Book> Books { get; set; }

   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Author>(entity =>
        {

            entity.Property(e => e.Bio).HasMaxLength(250);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Books__3214EC07D7743107");

            entity.HasIndex(e => e.Isbn, "UQ__Books__447D36EACD360EDF").IsUnique();

            entity.Property(e => e.Image).HasMaxLength(50);
            entity.Property(e => e.Isbn)
                .HasMaxLength(50)
                .HasColumnName("ISBN");
            entity.Property(e => e.Price).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Summary).HasMaxLength(250);
            entity.Property(e => e.Title).HasMaxLength(50);

            entity.HasOne(d => d.Author).WithMany(p => p.Books)
                .HasForeignKey(d => d.AuthorId)
                .HasConstraintName("FK_Books_ToTable");
        });

        modelBuilder.Entity<IdentityRole>().HasData(
            new IdentityRole
            {
                Name = "User",
                NormalizedName = "USER",
                Id= "3ad27c89-2eeb-4c2f-a169-8a5e89d8760e"
            },
            new IdentityRole
            {
                Name = "Administrator",
                NormalizedName = "ADMINISTRATOR",
                Id= "cdbf11ea-001b-4492-8022-ea37cf86f369"
            }
        );
        var hasher = new PasswordHasher<ApiUser>();

        modelBuilder.Entity<ApiUser>().HasData(
         new ApiUser
         {
             Id = "de0b5c13-6f18-4647-9b4c-5da7b213d15c",
             Email = "admin@bookstore.com",
             NormalizedEmail = "ADMIN@BOOKSTORE.COM",
             UserName = "admin@bookstore.com",
             NormalizedUserName = "ADMIN@BOOKSTORE.COM",
             FirstName = "System",
             LastName = "Admin",
             PasswordHash = hasher.HashPassword(null, "P@ssword1")

         },
         new ApiUser
         {
             Id = "7e1c2b3a-4d5e-6f7a-8b9c-0d1e2f3a4b5c",
             Email = "user@bookstore.com",
             NormalizedEmail = "USER@BOOKSTORE.COM",
             UserName = "user@bookstore.com",
             NormalizedUserName = "USER@BOOKSTORE.COM",
             FirstName = "System",
             LastName = "User",
             PasswordHash = hasher.HashPassword(null, "P@ssword2")

         }
     );
        modelBuilder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string>
            {
                RoleId = "3ad27c89-2eeb-4c2f-a169-8a5e89d8760e",
                UserId = "7e1c2b3a-4d5e-6f7a-8b9c-0d1e2f3a4b5c"
            },
            new IdentityUserRole<string>
            {
                RoleId = "cdbf11ea-001b-4492-8022-ea37cf86f369",
                UserId = "de0b5c13-6f18-4647-9b4c-5da7b213d15c"
            }
        );

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
