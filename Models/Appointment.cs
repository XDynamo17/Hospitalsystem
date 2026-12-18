using System.ComponentModel.DataAnnotations;

namespace HospitalSystem.Models
{
    public class Appointment
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Patient Name is required")]
        public string PatientName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Appointment Date is required")]
        public DateOnly AppointmentDate { get; set; }

        [Required(ErrorMessage = "Appointment Time is required")]
        public TimeOnly AppointmentTime { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }
    }
}
