using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Chatboard.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Controllers
{
	[Route("[controller]/[action]")]
	public class MessagesController : Controller
	{
		private readonly IMessageService _messageService;
		private readonly IMessageRepository _messageRepository;
		private readonly UserManager<IdentityUser> _userManager;

		public MessagesController(IMessageService messageService, IMessageRepository messageRepository, UserManager<IdentityUser> userManager)
		{
			_messageService = messageService;
			_messageRepository = messageRepository;
			_userManager = userManager;
		}

		[HttpGet]
		[AllowAnonymous]
		[Route("/Messages")] // friendly path
		public async Task<IActionResult> Index(CancellationToken cancellationToken)
		{
			var messages = await _messageService.GetPublicFeedAsync(50, cancellationToken);
			return View(messages);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		[Authorize]
		public async Task<IActionResult> Create(string content, CancellationToken cancellationToken)
		{
			if (string.IsNullOrWhiteSpace(content))
			{
				TempData["Error"] = "Message cannot be empty.";
				return RedirectToAction(nameof(Index));
			}

			var user = await _userManager.GetUserAsync(User);
			var displayName = user?.UserName ?? "Anonymous";
			await _messageService.PostAsync(user!.Id, displayName, content.Trim(), autoApprove: true, cancellationToken);

			return RedirectToAction(nameof(Index));
		}

		[HttpGet]
		[Authorize]
		public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
		{
			var message = await _messageRepository.GetByIdAsync(id, cancellationToken);
			if (message == null || message.IsDeleted)
			{
				return NotFound();
			}
			var user = await _userManager.GetUserAsync(User);
			if (user == null || (message.AuthorId != user.Id && !User.IsInRole("Admin")))
			{
				return Forbid();
			}
			return View(message);
		}

		[HttpPost]
		[Authorize]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(Guid id, string content, CancellationToken cancellationToken)
		{
			var message = await _messageRepository.GetByIdAsync(id, cancellationToken);
			if (message == null || message.IsDeleted)
			{
				return NotFound();
			}
			var user = await _userManager.GetUserAsync(User);
			if (user == null || (message.AuthorId != user.Id && !User.IsInRole("Admin")))
			{
				return Forbid();
			}
			if (string.IsNullOrWhiteSpace(content))
			{
				TempData["Error"] = "Message cannot be empty.";
				return RedirectToAction(nameof(Edit), new { id });
			}
			message.Content = content.Trim();
			await _messageRepository.UpdateAsync(message, cancellationToken);
			await _messageRepository.SaveChangesAsync(cancellationToken);
			TempData["Success"] = "Message updated.";
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		[Authorize]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteOwn(Guid id, CancellationToken cancellationToken)
		{
			var message = await _messageRepository.GetByIdAsync(id, cancellationToken);
			if (message == null || message.IsDeleted)
			{
				return NotFound();
			}
			var user = await _userManager.GetUserAsync(User);
			if (user == null || (message.AuthorId != user.Id && !User.IsInRole("Admin")))
			{
				return Forbid();
			}
			message.IsDeleted = true;
			await _messageRepository.SaveChangesAsync(cancellationToken);
			TempData["Success"] = "Message deleted.";
			return RedirectToAction(nameof(Index));
		}

		[HttpGet]
		[Authorize(Roles = "Admin")]
		public async Task<IActionResult> Moderate(CancellationToken cancellationToken)
		{
			var recent = await _messageRepository.GetRecentAsync(100, includeUnapproved: true, cancellationToken);
			var pending = recent.Where(m => !m.IsDeleted && !m.IsApproved).ToList();
			return View(pending);
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
		{
			await _messageService.ApproveAsync(id, cancellationToken);
			return RedirectToAction(nameof(Moderate));
		}

		[HttpPost]
		[Authorize(Roles = "Admin")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
		{
			await _messageService.DeleteAsync(id, cancellationToken);
			return RedirectToAction(nameof(Moderate));
		}
	}
}


