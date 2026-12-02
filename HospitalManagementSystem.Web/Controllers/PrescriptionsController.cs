using HospitalManagementSystem.Domain.DomainModels;
using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Domain.DTOs;
using HospitalManagementSystem.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Web.Controllers
{
    [Authorize(Roles = "Admin,Doctor")]
    public class PrescriptionsController : Controller
    {
        private readonly IPrescriptionService _prescriptionService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;
        private readonly IAppointmentService _appointmentService;
        private readonly IDrugService _drugService;

        public PrescriptionsController(
            IPrescriptionService prescriptionService,
            IPatientService patientService,
            IDoctorService doctorService,
            IAppointmentService appointmentService,
            IDrugService drugService)
        {
            _prescriptionService = prescriptionService;
            _patientService = patientService;
            _doctorService = doctorService;
            _appointmentService = appointmentService;
            _drugService = drugService;
        }

        public async Task<IActionResult> Index()
        {
            IEnumerable<PrescriptionDTO> prescriptions;

            if (User.IsInRole("Admin"))
            {
                prescriptions = await _prescriptionService.GetAllPrescriptionsAsync();
                ViewBag.UserRole = "Admin";
            }
            else if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null)
                {
                    return RedirectToAction("Index", "Home");
                }

                prescriptions = await _prescriptionService.GetPrescriptionsByDoctorAsync(currentDoctor.Id);
                ViewBag.UserRole = "Doctor";
                ViewBag.DoctorName = currentDoctor.Name;
            }
            else
            {
                prescriptions = Enumerable.Empty<PrescriptionDTO>();
            }
            return View("~/Views/Prescriptions/Index.cshtml", prescriptions.OrderByDescending(p => p.DateIssued));
        }

        public async Task<IActionResult> Create(int? patientId, int? appointmentId)
        {
            IEnumerable<PatientDTO> patients;
            IEnumerable<DoctorDTO> doctors;

            ViewBag.ReturnUrl = Request.Headers["Referer"].ToString();

            var userEmail = User.Identity?.Name;
            var allDoctors = await _doctorService.GetAllDoctorsAsync();
            var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

            if (User.IsInRole("Doctor"))
            {
                if (currentDoctor == null)
                {
                    return RedirectToAction("Index", "Home");
                }

                var myAppointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                var myPatientIds = myAppointments.Select(a => a.PatientId).Distinct().ToList();
                var allPatients = await _patientService.GetAllPatientsAsync();
                patients = allPatients.Where(p => myPatientIds.Contains(p.Id)).ToList();

                ViewBag.CurrentDoctorId = currentDoctor.Id;
                ViewBag.CurrentDoctorName = currentDoctor.Name;
                ViewBag.IsDoctor = true;

                if (!patients.Any())
                {
                    TempData["Warning"] = "You don't have any patients yet. Patients must have appointments with you first.";
                }
            }
            else 
            {
                patients = await _patientService.GetAllPatientsAsync();
                doctors = await _doctorService.GetAllDoctorsAsync();
                ViewBag.Doctors = doctors;
                ViewBag.IsDoctor = false;
            }

            ViewBag.Patients = patients;
            ViewBag.Appointments = await _appointmentService.GetAllAppointmentsAsync();

            var model = new CreatePrescriptionDTO
            {
                PatientId = patientId ?? 0,
                AppointmentId = appointmentId ?? 0,
                DoctorId = currentDoctor?.Id ?? 0,
                PrescriptionDate = DateTime.Now
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreatePrescriptionDTO createPrescriptionDTO)
        {
            if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null)
                {
                    return RedirectToAction("Index", "Home");
                }

                var myAppointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                var myPatientIds = myAppointments.Select(a => a.PatientId).Distinct().ToList();

                if (!myPatientIds.Contains(createPrescriptionDTO.PatientId))
                {
                    TempData["Error"] = "You can only create prescriptions for your own patients.";
                    return RedirectToAction(nameof(Create));
                }

                createPrescriptionDTO.DoctorId = currentDoctor.Id;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _prescriptionService.CreatePrescriptionAsync(createPrescriptionDTO);
                    TempData["Success"] = "Prescription created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    var realErrorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    ModelState.AddModelError("", "Error: " + realErrorMessage);
                }
            }

            if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor != null)
                {
                    var myAppointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                    var myPatientIds = myAppointments.Select(a => a.PatientId).Distinct().ToList();
                    var allPatients = await _patientService.GetAllPatientsAsync();
                    ViewBag.Patients = allPatients
            .Where(p => myPatientIds.Contains(p.Id))
            .GroupBy(p => p.Id) 
            .Select(g => g.First()) 
            .ToList();
                    ViewBag.CurrentDoctorId = currentDoctor.Id;
                    ViewBag.IsDoctor = true;
                }
            }
            else
            {
                ViewBag.Patients = await _patientService.GetAllPatientsAsync();
                ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
                ViewBag.IsDoctor = false;
            }

            ViewBag.Appointments = await _appointmentService.GetAllAppointmentsAsync();

            return View(createPrescriptionDTO);
        }


        [HttpGet]
        public async Task<IActionResult> CreateWithDrug(string medicineName, int? patientId)
        {
            IEnumerable<PatientDTO> patients;
            var userEmail = User.Identity?.Name;
            var allDoctors = await _doctorService.GetAllDoctorsAsync();
            var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

            if (User.IsInRole("Doctor"))
            {
                if (currentDoctor == null)
                {
                    return RedirectToAction("Index", "Home");
                }

                var myAppointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                var myPatientIds = myAppointments.Select(a => a.PatientId).Distinct().ToList();
                var allPatients = await _patientService.GetAllPatientsAsync();
                patients = allPatients.Where(p => myPatientIds.Contains(p.Id)).ToList();

                ViewBag.CurrentDoctorId = currentDoctor.Id;
                ViewBag.IsDoctor = true;
            }
            else
            {
                patients = await _patientService.GetAllPatientsAsync();
                ViewBag.Doctors = await _doctorService.GetAllDoctorsAsync();
                ViewBag.IsDoctor = false;
            }

            ViewBag.Patients = patients;
            ViewBag.Appointments = await _appointmentService.GetAllAppointmentsAsync();

            string recommendedDosage = "";
            if (!string.IsNullOrWhiteSpace(medicineName))
            {
                var drugInfo = await _drugService.SearchDrugAsync(medicineName);
                recommendedDosage = drugInfo?.RecommendedDosage ?? "";
            }

            var model = new CreatePrescriptionDTO
            {
                MedicineName = medicineName ?? "",
                Dosage = recommendedDosage,
                PatientId = patientId ?? 0,
                DoctorId = currentDoctor?.Id ?? 0,
                PrescriptionDate = DateTime.Now,
                Duration = 7,
                Instructions = ""
            };

            return View("Create", model);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var prescription = await _prescriptionService.GetPrescriptionByIdAsync(id);
            if (prescription == null)
            {
                return NotFound();
            }

            if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null || prescription.DoctorId != currentDoctor.Id)
                {
                    TempData["Error"] = "You can only delete your own prescriptions.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(prescription);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prescription = await _prescriptionService.GetPrescriptionByIdAsync(id);

            if (User.IsInRole("Doctor") && prescription != null)
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null || prescription.DoctorId != currentDoctor.Id)
                {
                    TempData["Error"] = "You can only delete your own prescriptions.";
                    return RedirectToAction(nameof(Index));
                }
            }

            try
            {
                await _prescriptionService.DeletePrescriptionAsync(id);
                TempData["Success"] = "Prescription deleted successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Could not delete prescription.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}