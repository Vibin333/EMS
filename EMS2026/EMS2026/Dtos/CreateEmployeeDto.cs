using System.ComponentModel.DataAnnotations;

namespace EMS2026.Dtos
{
    public class CreateEmployeeDto
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; }

        [Required]
        [MaxLength(100)]
        public string Department { get; set; }

        [Range(0, 99999999.99)]
        public decimal Salary { get; set; }
    }
}
