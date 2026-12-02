using HospitalManagementSystem.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Web.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;
        private readonly IAppointmentService _appointmentService;

        public HomeController(
            IDoctorService doctorService,
            IPatientService patientService,
            IAppointmentService appointmentService)
        {
            _doctorService = doctorService;
            _patientService = patientService;
            _appointmentService = appointmentService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.IsInRole("Admin"))
            {
                return await AdminDashboard();
            }
            else if (User.IsInRole("Doctor"))
            {
                return await DoctorDashboard();
            }
            else if (User.IsInRole("Patient"))
            {
                return await PatientDashboard();
            }

            return View("Index", Enumerable.Empty<object>());
        }

        private async Task<IActionResult> AdminDashboard()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            var patients = await _patientService.GetAllPatientsAsync();
            var appointments = await _appointmentService.GetAllAppointmentsAsync();
            var today = DateTime.Today;
            var upcomingToday = appointments.Where(a => a.AppointmentDate.Date == today);

            ViewBag.DoctorCount = doctors.Count();
            ViewBag.PatientCount = patients.Count();
            ViewBag.TotalAppointments = appointments.Count();
            ViewBag.UpcomingCount = upcomingToday.Count(); 
            ViewBag.UserRole = "Admin";

            var latestActivity = appointments
                .OrderByDescending(a => a.AppointmentDate)
                .Take(10);

            return View("Index", latestActivity);
        }
        public async Task<IActionResult> DoctorDashboard()
        {
            var userEmail = User.Identity?.Name;
            var allDoctors = await _doctorService.GetAllDoctorsAsync();
            var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

            if (currentDoctor == null) return RedirectToAction("Index", "Home");

            var myAllAppointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
            var today = DateTime.Today;

            var todaysAppointments = myAllAppointments
                .Where(a => a.AppointmentDate.Date == today)
                .OrderBy(a => a.AppointmentDate)
                .ToList();

            ViewBag.DoctorName = currentDoctor.Name;
            ViewBag.TodayCount = todaysAppointments.Count;
            ViewBag.TotalMyAppointments = myAllAppointments.Count();
            ViewBag.MyUniquePatients = myAllAppointments.Select(a => a.PatientId).Distinct().Count();
            ViewBag.NextPatient = todaysAppointments.FirstOrDefault(a => a.AppointmentDate > DateTime.Now);

            return View("DoctorDashboard", todaysAppointments);
        }
        private async Task<IActionResult> PatientDashboard()
        {
            var userEmail = User.Identity?.Name;
            var allPatients = await _patientService.GetAllPatientsAsync();
            var currentPatient = allPatients.FirstOrDefault(p => p.Email == userEmail);

            if (currentPatient == null)
            {
                ViewBag.UpcomingCount = 0;
                ViewBag.UserRole = "Patient";
                ViewBag.ErrorMessage = "Patient profile not found. Please contact administrator.";
                return View("PatientDashboard", Enumerable.Empty<HospitalManagementSystem.Domain.DTO.AppointmentDTO>());
            }
            var myAppointments = await _appointmentService.GetAppointmentsByPatientAsync(currentPatient.Id);
            var upcomingAppointments = myAppointments
                .Where(a => a.AppointmentDate > DateTime.Now && a.Status == "Scheduled")
                .OrderBy(a => a.AppointmentDate)
                .Take(5);

            ViewBag.UpcomingCount = upcomingAppointments.Count();
            ViewBag.UserRole = "Patient";
            ViewBag.CurrentPatientId = currentPatient.Id;

            return View("PatientDashboard", upcomingAppointments);
        }
    }
}