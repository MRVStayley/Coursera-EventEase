namespace EventEase.Models;

using System.ComponentModel.DataAnnotations;

public class User
{
    [Required(ErrorMessage = "An email address is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "A forename is required.")]
    [StringLength(50, MinimumLength = 1,
        ErrorMessage = "The forename must be between 1 and 50 characters.")]
    [RegularExpression(@"^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$",
        ErrorMessage = "The forename can contain letters, spaces, apostrophes, and hyphens only.")]
    public string Forename { get; set; } = "";

    [Required(ErrorMessage = "A surname is required.")]
    [StringLength(50, MinimumLength = 1,
        ErrorMessage = "The surname must be between 1 and 50 characters.")]
    [RegularExpression(@"^[\p{L}\p{M}]+(?:[ '-][\p{L}\p{M}]+)*$",
        ErrorMessage = "The surname can contain letters, spaces, apostrophes, and hyphens only.")]
    public string Surname { get; set; } = "";

    public string Address { get; set; } = "";
}