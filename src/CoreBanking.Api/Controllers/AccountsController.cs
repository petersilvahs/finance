using CoreBanking.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CoreBanking.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AccountsController : ControllerBase
{
    private readonly BankingDbContext _context;

    public AccountsController(BankingDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Lista todas as contas bancárias e saldos direto do PostgreSQL
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAccounts()
    {
        var accounts = await _context.Accounts
            .AsNoTracking()
            .Select(a => new
            {
                a.Id,
                a.AccountNumber,
                a.Agency,
                a.HolderName,
                a.Document,
                a.Balance,
                a.AvailableBalance,
                a.BlockedBalance,
                a.Currency,
                a.CreatedAt
            })
            .ToListAsync();

        return Ok(accounts);
    }

    /// <summary>
    /// Consulta uma conta específica por ID
    /// </summary>
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetAccountById(Guid id)
    {
        var account = await _context.Accounts
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id);

        if (account is null)
            return NotFound(new { message = "Conta não encontrada." });

        return Ok(account);
    }
}