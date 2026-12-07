using Microsoft.EntityFrameworkCore;
using DatingSite_API.Models;


namespace DatingSite_API.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options)
        {

        }


        public DbSet<Value> Values { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Photo> Photos { get; set; }

        public DbSet<Like> Likes { get; set; }

        public DbSet<Message> Messages { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            builder.Entity<Like>().HasKey(k => new { k.UserLikesId, k.UserIsLikedId });

            builder.Entity<Like>()
            .HasOne(u => u.UserIsLiked)
            .WithMany(u => u.UserLikes)
            .HasForeignKey(u => u.UserIsLikedId)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Like>()
            .HasOne(u => u.UserLikes)
            .WithMany(u => u.UserIsLiked)
            .HasForeignKey(u => u.UserLikesId)
            .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<Message>()
            .HasOne(u => u.Sender)
            .WithMany(m => m.MessagesSent)
            .OnDelete(DeleteBehavior.Restrict);


            builder.Entity<Message>()
            .HasOne(u => u.Recipient)
            .WithMany(m => m.MessagesReceived)
            .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<RefreshToken>()
                .HasIndex(token => token.TokenHash)
                .IsUnique();

            builder.Entity<RefreshToken>()
                .Property(token => token.TokenHash)
                .IsRequired();

            builder.Entity<RefreshToken>()
                .HasIndex(token => token.FamilyId);

            builder.Entity<RefreshToken>()
                .HasOne(token => token.User)
                .WithMany()
                .HasForeignKey(token => token.UserId)
                .OnDelete(DeleteBehavior.Cascade);

        }
    }
}