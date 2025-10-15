using System.ComponentModel.DataAnnotations;

public class ServiceModal{

    [Required, EmailAddress]
    public string Email {get; set; } = string.empty;

    //calendar

    //payment

    [Required]
    public int phone {get; set; } = 0

}