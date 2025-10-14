from System.ComponentModel.DataAnnotations;

public class BookingModal{

    [Required, EmailAddress]
    public string Email {get; set; } = string.empty;

    //calender stored as time
    //payment perhaps handled differently 
    //service selected
}