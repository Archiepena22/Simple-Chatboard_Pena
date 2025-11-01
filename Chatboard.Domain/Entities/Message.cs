using System;

namespace Chatboard.Domain.Entities
{
	public class Message
	{
		public Guid Id { get; set; }

		public string AuthorId { get; set; } = string.Empty;

		public string AuthorDisplayName { get; set; } = string.Empty;

		public string Content { get; set; } = string.Empty;

		public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;

		public bool IsApproved { get; set; } = true;

		public bool IsDeleted { get; set; }
	}
}


