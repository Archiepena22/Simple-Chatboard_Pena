using Chatboard.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Chatboard.Infrastructure.Data
{
	public class AppDbContext : IdentityDbContext<IdentityUser>
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{
		}

		public DbSet<Message> Messages => Set<Message>();

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<Message>(entity =>
			{
				entity.HasKey(m => m.Id);
				entity.Property(m => m.Content).IsRequired().HasMaxLength(1000);
				entity.Property(m => m.AuthorId).IsRequired();
				entity.Property(m => m.AuthorDisplayName).IsRequired().HasMaxLength(100);
				entity.HasIndex(m => m.CreatedAtUtc);
			});
		}
	}
}


