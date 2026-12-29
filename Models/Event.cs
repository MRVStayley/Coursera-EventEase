namespace EventEase.Models;

using System.ComponentModel.DataAnnotations;

public class Event
{
    [Range(1, int.MaxValue, ErrorMessage = "The event ID must be a positive number.")]
    public int Id { get; set; }

    [Required(ErrorMessage = "The event name is required.")]
    [StringLength(100, MinimumLength = 2,
        ErrorMessage = "The event name must be between 2 and 100 characters.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "The event date is required.")]
    [DataType(DataType.Date)]
    public DateTime Date { get; set; }

    [Required(ErrorMessage = "The event location is required.")]
    [StringLength(200, MinimumLength = 2,
        ErrorMessage = "The location must be between 2 and 200 characters.")]
    public string Location { get; set; } = "";
}