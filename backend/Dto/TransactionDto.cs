using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.JavaScript;

namespace backend.Dto;

public class TransactionDto
{
    [Required]
    public int PortfolioId { get; set; }
    [Required]
    public int AssetId { get; set; }
    [Required]
    public string Type { get; set; }
    [Required]
    [Range(0.00000001, double.MaxValue)]
    public decimal Quantity { get; set; }
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
    public decimal Fee { get; set; }
    public string? Notes { get; set; }
}