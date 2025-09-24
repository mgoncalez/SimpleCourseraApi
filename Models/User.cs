using System.ComponentModel.DataAnnotations;
using SimpleCourseraApi.Validation;

namespace SimpleCourseraApi.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int Age { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }

    public class CreateUserDto
    {
        /// <summary>
        /// User's full name (2-50 characters)
        /// </summary>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// User's email address (must be unique)
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [UniqueEmail]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's age (1-119 years)
        /// </summary>
        [Required(ErrorMessage = "Age is required")]
        [AgeRange(1, 119)]
        public int Age { get; set; }
    }

    public class UpdateUserDto
    {
        /// <summary>
        /// User's full name (2-50 characters)
        /// </summary>
        [Required(ErrorMessage = "Name is required")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// User's email address (must be unique)
        /// </summary>
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [UniqueEmail]
        public string Email { get; set; } = string.Empty;

        /// <summary>
        /// User's age (1-119 years)
        /// </summary>
        [Required(ErrorMessage = "Age is required")]
        [AgeRange(1, 119)]
        public int Age { get; set; }
    }
}