using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using backend.Database;
using Microsoft.EntityFrameworkCore;

namespace backend.Models;

[Table("RefreshTokens")]
[Index(nameof(Token), IsUnique = true)]
public class RefreshToken
{
    [Key]
    public int Id { get; set; }

    [ForeignKey(nameof(User))]
    public string  UserId { get; set; }

    [Required]
    public string Token { get; set; } = string.Empty; 
    public DateTime Expires { get; set; } 
    public DateTime Created { get; set; }
    
    [Required]
    public string CreatedByIp { get; set; } = string.Empty;

    public DateTime? Revoked { get; set; } 
    public string? RevokedByIp { get; set; }
    
    public string? ReplacedByToken { get; set; }

    [NotMapped]
    public bool IsExpired => DateTime.UtcNow >= Expires;
    [NotMapped]
    public bool IsRevoked => Revoked != null;
    [NotMapped]
    public bool IsActive => !IsRevoked && !IsExpired;
    
    [JsonIgnore]
    public User User { get; set; } = null!;

}