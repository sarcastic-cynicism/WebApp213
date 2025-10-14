using System.ComponentModel.DataAnnotations;

public class ContactModal
{
    [Required]
    public string Name {get; set; } = string.empty;

    [Required, EmailAddress]
    public string Email {get; set; } = string.empty;

    [Required]
    public string Message { get; set; } = string.empty

}