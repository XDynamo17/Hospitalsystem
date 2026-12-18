using HospitalSystem.Models;

namespace HospitalSystem.ViewModels
{
    public class DoctorListVM
    {
        public List<Doctor> Doctors { get; set; } = new List<Doctor>();
        public string? Name { get; set; }
        public string? Specialization { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
    }
}
