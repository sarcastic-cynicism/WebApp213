using System.ComponentModel.DataAnnotations;

public class BookingModal{

    [Required, EmailAddress]
    public string Email {get; set; } = string.Empty;

    //calender stored as time
    //payment perhaps handled differently 
    //service selected
}