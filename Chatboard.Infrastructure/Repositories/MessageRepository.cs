using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Chatboard.Domain.Entities;
using Chatboard.Domain.Interfaces;
using Chatboard.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chatboard.Infrastructure.Repositories
{
	public class MessageRepository : IMessageRepository
	{
		private readonly AppDbContext _dbContext;

		public MessageRepository(AppDbContext dbContext)
		{
			_dbContext = dbContext;
		}

		public async Task<Message?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
		{
			return await _dbContext.Messages.FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
		}

		public async Task<IReadOnlyList<Message>> GetRecentAsync(int take, bool includeUnapproved, CancellationToken cancellationToken = default)
		{
			IQueryable<Message> query = _dbContext.Messages.AsNoTracking().Where(m => !m.IsDeleted);
			if (!includeUnapproved)
			{
				query = query.Where(m => m.IsApproved);
			}
			// SQLite cannot ORDER BY DateTimeOffset; order in memory for the small feed size
			var list = await query.ToListAsync(cancellationToken);
			return list
				.OrderByDescending(m => m.CreatedAtUtc)
				.Take(take)
				.ToList();
		}

		public async Task AddAsync(Message message, CancellationToken cancellationToken = default)
		{
			await _dbContext.Messages.AddAsync(message, cancellationToken);
		}

		public Task UpdateAsync(Message message, CancellationToken cancellationToken = default)
		{
			_dbContext.Messages.Update(message);
			return Task.CompletedTask;
		}

		public Task SaveChangesAsync(CancellationToken cancellationToken = default)
		{
			return _dbContext.SaveChangesAsync(cancellationToken);
		}
	}
}


