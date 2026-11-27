using System.ComponentModel.DataAnnotations;

namespace StudentCourseRegistration.Models;

/// <summary>
/// A student registered for a course.
/// Validation rules use Data Annotations; the Controller checks
/// ModelState.IsValid before saving.
/// </summary>
public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Name is required.")]
    [StringLength(50, MinimumLength = 3,
        ErrorMessage = "Name must be between 3 and 50 characters.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Course is required.")]
    [StringLength(50, ErrorMessage = "Course cannot exceed 50 characters.")]
    public string Course { get; set; } = string.Empty;

    [Required(ErrorMessage = "Semester is required.")]
    [Range(1, 8, ErrorMessage = "Semester must be between 1 and 8.")]
    public int Semester { get; set; }
}
