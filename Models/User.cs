using System.ComponentModel.DataAnnotations;

namespace AgendaApi.Models;

public class User
{
  public Guid Id { get; set; } = Guid.NewGuid();
  [Required, StringLength(80)]
  public string Name { get; set; } = string.Empty;

  [Required, EmailAddress, StringLength(160)]
  public string Email { get; set; } = string.Empty;

  [Required]
  public string PasswordHash { get; set; } = string.Empty;

  public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}