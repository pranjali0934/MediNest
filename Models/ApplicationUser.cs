using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MediNestHMS.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Specialization { get; set; } // For doctors

        public virtual ICollection<Appointment> PatientAppointments { get; set; } = new List<Appointment>();
        public virtual ICollection<Appointment> DoctorAppointments { get; set; } = new List<Appointment>();
    }
}
