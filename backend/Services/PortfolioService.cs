using backend.Database;
using backend.Dto;
using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Services;

public class PortfolioService
{
    private readonly ApiDbContext _context;

    public PortfolioService(ApiDbContext context)
    {
        _context = context;
    }
    
    public async Task<Portfolio?> GetPortfolioAsync(string userId)
    {
        return await _context.Portfolios.FirstOrDefaultAsync(p => p.UserId == userId);
    }
    

    public async Task<Portfolio> CreatePortfolioAsync(CreatePortfolioDto dto)
    {
        var newPortfolio = new Portfolio
        {
            UserId = dto.UserId,
            Name = dto.Name,
            Description = "",
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            Investments = new List<Investment>(),
            PortfolioValues = new List<PortfolioValue>()
        };

        _context.Portfolios.Add(newPortfolio);
        await _context.SaveChangesAsync();

        return newPortfolio;
    }

    public async Task<PortfolioValue?> UpdatePortfolioValueAsync(int portfolioId)
    {

        var totalValue = await _context.Investments
            .Where(i => i.PortfolioId == portfolioId)
            .Select(i => new 
            {
                Quantity = i.Transactions.Where(t => t.Type == "BUY").Sum(t => t.Quantity) -
                           i.Transactions.Where(t => t.Type == "SELL").Sum(t => t.Quantity),
                Price = i.Asset.CurrentPriceClose 
            })
            .Where(x => x.Quantity > 0) 
            .SumAsync(x => x.Quantity * x.Price);
        
        var lastValue = await _context.PortfolioValues
            .Where(pv => pv.PortfolioId == portfolioId)
            .OrderByDescending(pv => pv.Date)
            .FirstOrDefaultAsync();

        if (lastValue?.TotalValue == totalValue)
            return lastValue;

        var newPortfolioValue = new PortfolioValue
        {
            PortfolioId = portfolioId,
            TotalValue = totalValue,
            Date = DateTime.UtcNow
        };

        _context.PortfolioValues.Add(newPortfolioValue);
        await _context.SaveChangesAsync();

        return newPortfolioValue;
    }
    
    public async Task<List<PortfolioValue>> GetPortfolioValuesAsync(int portfolioId)
    {
        var lastCompleteMonth = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1)
            .AddDays(-1)
            .ToUniversalTime();
        var startDate = new DateTime(lastCompleteMonth.Year, lastCompleteMonth.Month, 1)
            .AddMonths(-11)
            .ToUniversalTime();

        var portfolioValues = await _context.PortfolioValues
            .Where(pv => pv.PortfolioId == portfolioId &&
                         pv.Date >= startDate &&
                         pv.Date <= lastCompleteMonth)
            .GroupBy(pv => new { pv.Date.Year, pv.Date.Month })
            .Select(g => new PortfolioValue
            {
                PortfolioId = g.OrderByDescending(x => x.Date).First().PortfolioId,
                Date = g.OrderByDescending(x => x.Date).First().Date,
                TotalValue = g.OrderByDescending(x => x.Date).First().TotalValue
            })
            .OrderBy(pv => pv.Date)
            .ToListAsync();

        return portfolioValues;
    }
    
    public async Task<Dictionary<string, decimal>> GetPortfolioComposition(int portfolioId)
    {
        var investmentTypes = await _context.Investments
            .Where(i => i.PortfolioId == portfolioId)
            .Select(i => new 
            {
                InvestmentId = i.Id,
                AssetTypeName = i.Asset.AssetType.Name
            })
            .ToListAsync();

        var transactions = await _context.Transactions
            .Where(t => t.Investment.PortfolioId == portfolioId)
            .Select(t => new
            {
                InvestmentId = t.InvestmentId,
                Value = (t.Type == "BUY" ? 1 : -1) * t.Quantity * t.Price
            })
            .ToListAsync();

        var groupedInvestments = investmentTypes
            .Join(transactions,
                inv => inv.InvestmentId,
                trans => trans.InvestmentId,
                (inv, trans) => new { inv.AssetTypeName, trans.Value })
            .GroupBy(x => x.AssetTypeName)
            .ToDictionary(
                g => g.Key,
                g => g.Sum(x => x.Value)
            )
            .Where(kvp => kvp.Value > 0)
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

        var totalPortfolioValue = groupedInvestments.Values.Sum();

        return groupedInvestments.ToDictionary(
            g => g.Key,
            g => totalPortfolioValue == 0 ? 0 : (g.Value / totalPortfolioValue) * 100
        );
    }


}
