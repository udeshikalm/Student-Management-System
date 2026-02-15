using System.ComponentModel.DataAnnotations;
namespace StudentApi.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string ContactNumber { get; set; }

    }
}
