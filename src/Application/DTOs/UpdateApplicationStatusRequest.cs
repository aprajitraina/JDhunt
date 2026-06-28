using System.ComponentModel.DataAnnotations;

namespace JDhunt.Application.DTOs;

public class UpdateApplicationStatusRequest
{
    [Required]
    public string Status { get; set; } = string.Empty;
}
