using System.ComponentModel.DataAnnotations;

namespace SAGARDHAKALASSIGNMENT_SMS.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        // Navigation property
        public ICollection<Student>? Students { get; set; }
    }
}