using System.ComponentModel.DataAnnotations;

namespace practical_be.DTOs
{
    public class EmployeeDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [Range(18, 60)]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$")]
        public string MobileNumber { get; set; }
    }
}
