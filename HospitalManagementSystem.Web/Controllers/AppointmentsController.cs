using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Web.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IDoctorService _doctorService;
        private readonly IPatientService _patientService;

        public AppointmentsController(
            IAppointmentService appointmentService,
            IDoctorService doctorService,
            IPatientService patientService)
        {
            _appointmentService = appointmentService;
            _doctorService = doctorService;
            _patientService = patientService;
        }

        public async Task<IActionResult> Index()
        {
            var userEmail = User.Identity?.Name;
            IEnumerable<AppointmentDTO> appointments = Enumerable.Empty<AppointmentDTO>();

            if (User.IsInRole("Admin"))
            {
                appointments = await _appointmentService.GetAllAppointmentsAsync();
                ViewBag.UserRole = "Admin";
            }
            else if (User.IsInRole("Doctor"))
            {
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor != null)
                {
                    appointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                    ViewBag.DoctorName = currentDoctor.Name;
                }
                ViewBag.UserRole = "Doctor";
            }
            else if (User.IsInRole("Patient"))
            {
                var allPatients = await _patientService.GetAllPatientsAsync();
                var currentPatient = allPatients.FirstOrDefault(p => p.Email == userEmail);

                if (currentPatient != null)
                {
                    appointments = await _appointmentService.GetAppointmentsByPatientAsync(currentPatient.Id);
                }
                ViewBag.UserRole = "Patient";
            }

            var sortedAppointments = appointments.OrderByDescending(a => a.AppointmentDate).ToList();

            return View(sortedAppointments);
        }

        public async Task<IActionResult> Details(int id)
        {
            ViewBag.ReturnUrl = Request.Headers["Referer"].ToString();
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null) return NotFound();

            if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null || appointment.DoctorId != currentDoctor.Id)
                {
                    TempData["Error"] = "You can only view your own appointments.";
                    return RedirectToAction(nameof(Index));
                }
            }
            else if (User.IsInRole("Patient"))
            {
                var userEmail = User.Identity?.Name;
                var allPatients = await _patientService.GetAllPatientsAsync();
                var currentPatient = allPatients.FirstOrDefault(p => p.Email == userEmail);

                if (currentPatient == null || appointment.PatientId != currentPatient.Id)
                {
                    return Forbid();
                }
            }

            var allPatientsForEmail = await _patientService.GetAllPatientsAsync();
            var patient = allPatientsForEmail.FirstOrDefault(p => p.Id == appointment.PatientId);
            ViewBag.PatientEmail = patient?.Email ?? "N/A";

            return View(appointment);
        }

        [Authorize(Roles = "Admin,Patient,Doctor")]
        public async Task<IActionResult> Create(int? doctorId)
        {
            ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            ViewBag.SelectedDoctorId = doctorId;

            var timeSlots = new List<string>();
            var start = DateTime.Today.AddHours(8);
            while (start <= DateTime.Today.AddHours(16))
            {
                timeSlots.Add(start.ToString("HH:mm"));
                start = start.AddMinutes(30);
            }
            ViewBag.AvailableTimeSlots = timeSlots;

            if (User.IsInRole("Patient"))
            {
                var userEmail = User.Identity?.Name;
                var allPatients = await _patientService.GetAllPatientsAsync();
                var currentPatient = allPatients.FirstOrDefault(p => p.Email == userEmail);

                if (currentPatient == null) return RedirectToAction("Index", "Home");

                ViewBag.IsPatient = true;
                ViewBag.CurrentPatient = currentPatient;
            }
            else
            {
                ViewBag.Patients = await _patientService.GetAllPatientsAsync();
                ViewBag.IsPatient = false;
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Patient,Doctor")]
        public async Task<IActionResult> Create(CreateAppointmentDTO createAppointmentDTO, string selectedTime)
        {
            if (!string.IsNullOrEmpty(selectedTime))
            {
                var timeParts = selectedTime.Split(':');
                createAppointmentDTO.AppointmentDate = createAppointmentDTO.AppointmentDate.Date
                    .AddHours(int.Parse(timeParts[0]))
                    .AddMinutes(int.Parse(timeParts[1]));
            }

            if (User.IsInRole("Patient"))
            {
                var userEmail = User.Identity?.Name;
                var allPatients = await _patientService.GetAllPatientsAsync();
                var currentPatient = allPatients.FirstOrDefault(p => p.Email == userEmail);
                if (currentPatient != null) createAppointmentDTO.PatientId = currentPatient.Id;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _appointmentService.CreateAppointmentAsync(createAppointmentDTO);
                    TempData["SuccessMessage"] = "Appointment scheduled successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
            }

                ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
            ViewBag.Patients = await _patientService.GetAllPatientsAsync();
            var timeSlots = new List<string>();
            var s = DateTime.Today.AddHours(8);
            while (s <= DateTime.Today.AddHours(16))
            {
                timeSlots.Add(s.ToString("HH:mm"));
                s = s.AddMinutes(30);
            }
            ViewBag.AvailableTimeSlots = timeSlots;

            return View(createAppointmentDTO);
        }

        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Edit(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null) return NotFound();

            if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null || appointment.DoctorId != currentDoctor.Id)
                {
                    TempData["Error"] = "You can only edit your own appointments.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var updateDto = new UpdateAppointmentDTO
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                Status = Enum.TryParse<AppointmentStatus>(appointment.Status, out var tempStatus)
                    ? tempStatus
                    : AppointmentStatus.Scheduled,
                Reason = appointment.Reason,
                Notes = appointment.Notes
            };

            return View(updateDto);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateAppointmentDTO updateAppointmentDTO)
        {
            if (id != updateAppointmentDTO.Id) return NotFound();

            if (User.IsInRole("Doctor"))
            {
                var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null || appointment.DoctorId != currentDoctor.Id)
                {
                    TempData["Error"] = "You can only edit your own appointments.";
                    return RedirectToAction(nameof(Index));
                }
            }

            if (ModelState.IsValid)
            {
                await _appointmentService.UpdateAppointmentAsync(updateAppointmentDTO);
                TempData["Success"] = "Appointment updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(updateAppointmentDTO);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null) return NotFound();
            return View(appointment);
        }



        [HttpPost, ActionName("Delete")]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _appointmentService.DeleteAppointmentAsync(id);
            TempData["Success"] = "Appointment deleted successfully!";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Upcoming()
        {
            IEnumerable<AppointmentDTO> appointments;

            if (User.IsInRole("Patient"))
            {
                var userEmail = User.Identity?.Name;
                var allPatients = await _patientService.GetAllPatientsAsync();
                var currentPatient = allPatients.FirstOrDefault(p => p.Email == userEmail);

                if (currentPatient != null)
                {
                    var myApps = await _appointmentService.GetAppointmentsByPatientAsync(currentPatient.Id);
                    appointments = myApps.Where(a => a.AppointmentDate > DateTime.Now && a.Status == "Scheduled");
                }
                else
                {
                    appointments = Enumerable.Empty<AppointmentDTO>();
                }
            }
            else if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor != null)
                {
                    var myApps = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                    appointments = myApps.Where(a => a.AppointmentDate > DateTime.Now && a.Status == "Scheduled");
                }
                else
                {
                    appointments = Enumerable.Empty<AppointmentDTO>();
                }
            }
            else
            {
                appointments = await _appointmentService.GetUpcomingAppointmentsAsync();
            }

            return View(appointments);
        }



        [HttpPost]
        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> UpdateStatus(int id, string status)
        {
            var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
            if (appointment == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null || appointment.DoctorId != currentDoctor.Id)
                {
                    return Forbid();
                }
            }

            var updateDto = new UpdateAppointmentDTO
            {
                Id = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                Status = Enum.TryParse<AppointmentStatus>(status, out var newStatus)
                    ? newStatus
                    : AppointmentStatus.Scheduled,
                Reason = appointment.Reason,
                Notes = appointment.Notes
            };

            await _appointmentService.UpdateAppointmentAsync(updateDto);

            TempData["Success"] = $"Appointment status updated to {status}!";
            return RedirectToAction(nameof(Index));
        }
    }
}