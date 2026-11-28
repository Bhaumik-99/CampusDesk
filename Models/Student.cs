using System.ComponentModel.DataAnnotations;

namespace CampusDesk.Models;

public sealed class Student
{
    public int Id { get; set; }

    [Required, StringLength(30)]
    [Display(Name = "Admission number")]
    public string AdmissionNumber { get; set; } = "";

    [Required, StringLength(80)]
    [Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [Required, StringLength(80)]
    [Display(Name = "Last name")]
    public string LastName { get; set; } = "";

    [EmailAddress, StringLength(160)]
    public string? Email { get; set; }

    [Phone, StringLength(30)]
    public string? Phone { get; set; }

    [Required, StringLength(100)]
    public string Course { get; set; } = "";

    [Range(1, 12)]
    public int Semester { get; set; } = 1;

    [DataType(DataType.Date)]
    [Display(Name = "Date of birth")]
    public DateTime? DateOfBirth { get; set; }

    [Required]
    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public string FullName => $"{FirstName} {LastName}";
}
