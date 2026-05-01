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
    public class AccountController : ControllerBase
    {
        private readonly FinanceDbContext _context;

        public AccountController(FinanceDbContext context)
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
        public async Task<IActionResult> GetAccounts()
        {
            var userId = GetUserId();

            var accounts = await _context.Accounts
                .Where(a => a.UserId == userId)
                .Select(a => new AccountResponseDto
                {
                    Id = a.Id,
                    Name = a.Name
                })
                .ToListAsync();

            return Ok(accounts);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAccount([FromBody] AccountCreateDto request)
        {
            var userId = GetUserId();

            var account = new Account
            {
                Name = request.Name,
                UserId = userId
            };

            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();

            return Ok(new AccountResponseDto { Id = account.Id, Name = account.Name });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAccount(Guid id, [FromBody] AccountUpdateDto request)
        {
            var userId = GetUserId();

            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (account == null)
                return NotFound("Hesap bulunamadı veya bu hesabı düzenleme yetkiniz yok.");

            account.Name = request.Name;

            await _context.SaveChangesAsync();

            return Ok(new AccountResponseDto { Id = account.Id, Name = account.Name });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAccount(Guid id)
        {
            var userId = GetUserId();

            var account = await _context.Accounts.FirstOrDefaultAsync(a => a.Id == id && a.UserId == userId);

            if (account == null)
                return NotFound("Hesap bulunamadı veya bu hesabı silme yetkiniz yok.");

            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            return Ok("Hesap başarıyla silindi.");
        }
    }
}