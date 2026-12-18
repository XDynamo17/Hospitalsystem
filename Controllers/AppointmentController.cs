using HospitalSystem.Data;
using HospitalSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Controllers
{
    public class AppointmentController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AppointmentController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var appointments = _context.Appointments
                .Include(a => a.Doctor)
                .OrderByDescending(a => a.Id)
                .ToList();

            return View(appointments);
        }

        [HttpGet]
        public IActionResult Create(int doctorId)
        {
            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == doctorId);
            if (doctor == null)
            {
                return NotFound();
            }

            ViewBag.DoctorName = doctor.Name;
            ViewBag.DoctorSpecialization = doctor.Specialization;

            var model = new Appointment
            {
                DoctorId = doctor.Id
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                _context.Appointments.Add(appointment);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            var doctor = _context.Doctors.FirstOrDefault(d => d.Id == appointment.DoctorId);
            ViewBag.DoctorName = doctor?.Name ?? "";
            ViewBag.DoctorSpecialization = doctor?.Specialization ?? "";

            return View(appointment);
        }
    }
}
