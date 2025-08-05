using backend.Database;
using backend.Dto;
using backend.Extensions;
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransactionController : ControllerBase
{
    private readonly TransactionService _transactionService;

    public TransactionController(TransactionService transactionService)
    {
        _transactionService = transactionService;
    }
    
    [HttpGet("{id:int}", Name = "GetTransaction")]
    public async Task<IActionResult> GetTransaction(int id)
    {
        var userId = User.GetUserId();
        if (userId == String.Empty)
            return Unauthorized();
        
        var transaction = await _transactionService.GetTransactionAsync(id, userId);
        if (transaction == null) 
        {
            return NotFound();
        }
    
        return Ok(transaction);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateTransaction([FromBody] TransactionDto transactionDto)
    {
        var userId = User.GetUserId();
        if (userId == null) return Unauthorized();
        try
        {
            var transaction = await _transactionService.CreateTransactionAsync(transactionDto, userId!);
            return CreatedAtAction(nameof(GetTransaction), new { id = transaction.Id }, transaction);

        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}


