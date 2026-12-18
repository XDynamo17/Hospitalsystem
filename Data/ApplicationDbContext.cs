using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Doctor>().HasData(
                new Doctor { Id = 1, Name = "Dr Ahmed Hassan", Specialization = "Cardiology", Img = "doctor1.jpg" },
                new Doctor { Id = 2, Name = "Dr Ali Mohamed", Specialization = "Dentist", Img = "doctor2.jpg" },
                new Doctor { Id = 3, Name = "Dr Mohamed Khaled", Specialization = "Dermatology", Img = "doctor3.jpg" },
                new Doctor { Id = 4, Name = "Dr Samir Ebrahim", Specialization = "Pediatrics", Img = "doctor4.jpg" },
                new Doctor { Id = 5, Name = "Dr Omar Tarek", Specialization = "Orthopedics", Img = "doctor5.jpg" },
                new Doctor { Id = 6, Name = "Dr Youssef Adel", Specialization = "Neurology", Img = "doctor6.jpg" }
            );
        }
    }
}
