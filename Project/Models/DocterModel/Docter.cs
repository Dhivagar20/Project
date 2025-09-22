using System.ComponentModel.DataAnnotations;

namespace Project.Models.Docter
{
    public class Docter
    {
        [Key]
        public int DoctorId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [StringLength(100)]
        public string Specialization { get; set; }

        [Required]
        [Phone]
        public string ContactNumber { get; set; }

        // New properties for availability
        //public bool IsAvailable { get; set; } = true;
        //public string AvailabilityScheduleTime { get; set; }

        public bool IsAvailable { get; set; } = false;

        // Changed from string to bool and renamed for clarity
        public bool IsFree { get; set; }

    }
}