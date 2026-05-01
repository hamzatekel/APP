using System.Security.Claims;
using API.Data.Context;
using API.Models.DTOs;
using API.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;

namespace API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class TransactionController : ControllerBase
    {
        private readonly FinanceDbContext _context;

        public TransactionController(FinanceDbContext context)
        {
            _context = context;
        }

        private Guid GetUserId()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier) ??
                               User.FindFirstValue(JwtRegisteredClaimNames.Sub);

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userId))
            {
                throw new UnauthorizedAccessException("Geçersiz token. Kullanıcı kimliği doğrulanamadı.");
            }

            return userId;
        }

        [HttpGet]
        public async Task<IActionResult> GetTransactions([FromQuery] Guid? accountId)
        {
            var userId = GetUserId();

            var userAccountIds = await _context.Accounts
                .Where(a => a.UserId == userId)
                .Select(a => a.Id)
                .ToListAsync();

            var query = _context.Transactions
                .Include(t => t.Account)
                .Include(t => t.Category)
                .Where(t => userAccountIds.Contains(t.AccountId));

            if (accountId.HasValue && userAccountIds.Contains(accountId.Value))
            {
                query = query.Where(t => t.AccountId == accountId.Value);
            }

            var transactions = await query
                .OrderByDescending(t => t.Date)
                .Select(t => new TransactionResponseDto
                {
                    Id = t.Id,
                    AccountId = t.AccountId,
                    AccountName = t.Account.Name,
                    CategoryId = t.CategoryId,
                    CategoryName = t.Category.Name,
                    TransactionType = (int)t.Category.Type,
                    Amount = t.Amount,
                    Date = t.Date,
                    Description = t.Description
                })
                .ToListAsync();

            return Ok(transactions);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTransaction([FromBody] TransactionCreateDto request)
        {
            var userId = GetUserId();


            var accountExists = await _context.Accounts.AnyAsync(a => a.Id == request.AccountId && a.UserId == userId);
            if (!accountExists)
                return BadRequest("Geçersiz hesap. Bu hesaba işlem ekleme yetkiniz yok.");

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId);
            if (!categoryExists)
                return BadRequest("Geçersiz kategori seçimi.");

            var transaction = new Transaction
            {
                AccountId = request.AccountId,
                CategoryId = request.CategoryId,
                Amount = request.Amount,
                Date = request.Date,
                Description = request.Description
            };

            _context.Transactions.Add(transaction);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "İşlem başarıyla eklendi.", TransactionId = transaction.Id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTransaction(Guid id, [FromBody] TransactionUpdateDto request)
        {
            var userId = GetUserId();

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.Id == id && t.Account.UserId == userId);

            if (transaction == null)
                return NotFound("İşlem bulunamadı veya düzenleme yetkiniz yok.");

            if (transaction.AccountId != request.AccountId)
            {
                var newAccountExists = await _context.Accounts.AnyAsync(a => a.Id == request.AccountId && a.UserId == userId);
                if (!newAccountExists)
                    return BadRequest("Hedef hesap size ait değil.");
            }

            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == request.CategoryId);
            if (!categoryExists)
                return BadRequest("Geçersiz kategori seçimi.");

            transaction.AccountId = request.AccountId;
            transaction.CategoryId = request.CategoryId;
            transaction.Amount = request.Amount;
            transaction.Date = request.Date;
            transaction.Description = request.Description;

            await _context.SaveChangesAsync();

            return Ok(new { Message = "İşlem başarıyla güncellendi." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTransaction(Guid id)
        {
            var userId = GetUserId();

            var transaction = await _context.Transactions
                .Include(t => t.Account)
                .FirstOrDefaultAsync(t => t.Id == id && t.Account.UserId == userId);

            if (transaction == null)
                return NotFound("İşlem bulunamadı veya silme yetkiniz yok.");

            _context.Transactions.Remove(transaction);
            await _context.SaveChangesAsync();

            return Ok(new { Message = "İşlem başarıyla silindi." });
        }
    }
}