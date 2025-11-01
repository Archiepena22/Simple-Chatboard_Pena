using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Chatboard.Domain.Entities;

namespace Chatboard.Domain.Interfaces
{
	public interface IMessageRepository
	{
		Task<Message?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

		Task<IReadOnlyList<Message>> GetRecentAsync(int take, bool includeUnapproved, CancellationToken cancellationToken = default);

		Task AddAsync(Message message, CancellationToken cancellationToken = default);

		Task UpdateAsync(Message message, CancellationToken cancellationToken = default);

		Task SaveChangesAsync(CancellationToken cancellationToken = default);
	}
}


