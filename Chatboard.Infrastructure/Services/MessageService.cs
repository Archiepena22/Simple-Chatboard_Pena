using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Chatboard.Domain.Entities;
using Chatboard.Domain.Interfaces;

namespace Chatboard.Infrastructure.Services
{
	public class MessageService : IMessageService
	{
		private readonly IMessageRepository _messageRepository;

		public MessageService(IMessageRepository messageRepository)
		{
			_messageRepository = messageRepository;
		}

		public Task<IReadOnlyList<Message>> GetPublicFeedAsync(int take, CancellationToken cancellationToken = default)
		{
			return _messageRepository.GetRecentAsync(take, includeUnapproved: false, cancellationToken);
		}

		public async Task PostAsync(string authorId, string authorDisplayName, string content, bool autoApprove, CancellationToken cancellationToken = default)
		{
			var message = new Message
			{
				Id = Guid.NewGuid(),
				AuthorId = authorId,
				AuthorDisplayName = authorDisplayName,
				Content = content,
				CreatedAtUtc = DateTimeOffset.UtcNow,
				IsApproved = autoApprove
			};

			await _messageRepository.AddAsync(message, cancellationToken);
			await _messageRepository.SaveChangesAsync(cancellationToken);
		}

		public async Task ApproveAsync(Guid id, CancellationToken cancellationToken = default)
		{
			var message = await _messageRepository.GetByIdAsync(id, cancellationToken);
			if (message == null)
			{
				return;
			}
			message.IsApproved = true;
			await _messageRepository.SaveChangesAsync(cancellationToken);
		}

		public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
		{
			var message = await _messageRepository.GetByIdAsync(id, cancellationToken);
			if (message == null)
			{
				return;
			}
			message.IsDeleted = true;
			await _messageRepository.SaveChangesAsync(cancellationToken);
		}
	}
}


