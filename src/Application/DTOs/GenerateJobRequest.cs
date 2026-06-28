using System.ComponentModel.DataAnnotations;

namespace JDhunt.Application.DTOs;

public class GenerateJobRequest
{
    [Required]
    [EmailAddress]
    public string RecruiterEmail { get; set; } = string.Empty;

    [Required]
    [MinLength(50)]
    public string JobDescription { get; set; } = string.Empty;
}
