using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Chatboard.Domain.Entities;

namespace Chatboard.Domain.Interfaces
{
	public interface IMessageService
	{
		Task<IReadOnlyList<Message>> GetPublicFeedAsync(int take, CancellationToken cancellationToken = default);

		Task PostAsync(string authorId, string authorDisplayName, string content, bool autoApprove, CancellationToken cancellationToken = default);

		Task ApproveAsync(Guid id, CancellationToken cancellationToken = default);

		Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
	}
}


