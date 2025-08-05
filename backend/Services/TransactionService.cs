using backend.Database;
using backend.Dto;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class TransactionService
{
    private readonly ApiDbContext _context;
    private readonly AccountBalanceService _accountBalanceService;

    public TransactionService(ApiDbContext context, AccountBalanceService accountBalanceService)
    {
        _context = context;
        _accountBalanceService = accountBalanceService;
    }

    public async Task<Transaction?> GetTransactionAsync(int transactionId, string userId)
    {
        var transaction = await _context.Transactions
            .Include(t => t.Investment)
            .ThenInclude(i => i.Portfolio)
            .FirstOrDefaultAsync(t => t.Id == transactionId);

        if (transaction == null || transaction.Investment.Portfolio.UserId != userId)
        {
            return null;
        }

        return transaction;
    }

     public async Task<Transaction> CreateTransactionAsync(TransactionDto dto, string userId)
    {
        var portfolio = await _context.Portfolios
            .FirstOrDefaultAsync(p => p.Id == dto.PortfolioId && p.UserId == userId);
        
        if (portfolio == null)
        {
            throw new UnauthorizedAccessException("Użytkownik nie ma uprawnień do tego portfolio.");
        }

        decimal transactionCost = dto.Quantity * dto.Price + dto.Fee;

        if (dto.Type.ToUpper() == "BUY")
        {
            bool hasFunds = await _accountBalanceService.DeductBalance(dto.PortfolioId, transactionCost);
            if (!hasFunds)
            {
                throw new InvalidOperationException("Niewystarczające środki na przeprowadzenie transakcji.");
            }
        }
        else if (dto.Type.ToUpper() == "SELL")
        {
            await _accountBalanceService.AddBalance(dto.PortfolioId, transactionCost);
        }
        else
        {
            throw new ArgumentException("Nieprawidłowy typ transakcji. Oczekiwano 'BUY' lub 'SELL'.");
        }

        var investment = await GetOrCreateInvestmentAsync(dto.PortfolioId, dto.AssetId);

        var transaction = new Transaction
        {
            InvestmentId = investment.Id, 
            Type = dto.Type.ToUpper(),
            Quantity = dto.Quantity,
            Price = dto.Price,
            TransactionDate = DateTime.UtcNow,
            Fee = dto.Fee,
            Notes = dto.Notes ?? String.Empty
        };

        _context.Transactions.Add(transaction);
        await _context.SaveChangesAsync();

        return transaction; 
    }

    
    private async Task<Investment> GetOrCreateInvestmentAsync(int portfolioId, int assetId)
    {
        var existingInvestment = await _context.Investments
            .FirstOrDefaultAsync(i => i.PortfolioId == portfolioId && i.AssetId == assetId);

        if (existingInvestment != null)
        {
            return existingInvestment;
        }
        
        var newInvestment = new Investment
        {
            PortfolioId = portfolioId,
            AssetId = assetId,
        };

        _context.Investments.Add(newInvestment);
        
        return newInvestment;
    }
}
