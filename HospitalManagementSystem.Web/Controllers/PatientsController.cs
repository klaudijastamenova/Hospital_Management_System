using HospitalManagementSystem.Domain.DTO;
using HospitalManagementSystem.Service.Implementation;
using HospitalManagementSystem.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Web.Controllers
{
    [Authorize]
    public class PatientsController : Controller
    {
        private readonly IPatientService _patientService;
        private readonly IAppointmentService _appointmentService;
        private readonly IPrescriptionService _prescriptionService;
        private readonly IMedicalRecordService _medicalRecordService;
        private readonly IDoctorService _doctorService;

        public PatientsController(
            IPatientService patientService,
            IAppointmentService appointmentService,
            IPrescriptionService prescriptionService,
            IMedicalRecordService medicalRecordService,
            IDoctorService doctorService)
        {
            _patientService = patientService;
            _appointmentService = appointmentService;
            _prescriptionService = prescriptionService;
            _medicalRecordService = medicalRecordService;
            _doctorService = doctorService;
        }

        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Index(string searchTerm)
        {
            IEnumerable<PatientDTO> patients;
            ViewBag.CurrentSearch = searchTerm; 

            if (User.IsInRole("Admin"))
            {
                patients = await _patientService.GetAllPatientsAsync();
                ViewBag.UserRole = "Admin";
            }
            else if (User.IsInRole("Doctor"))
            {
                var userEmail = User.Identity?.Name;
                var allDoctors = await _doctorService.GetAllDoctorsAsync();
                var currentDoctor = allDoctors.FirstOrDefault(d => d.Email == userEmail);

                if (currentDoctor == null) return RedirectToAction("Index", "Home");

                var myAppointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                var myPatientIds = myAppointments.Select(a => a.PatientId).Distinct().ToHashSet();
                var allPatients = await _patientService.GetAllPatientsAsync();

                patients = allPatients
                .Where(p => myPatientIds.Contains(p.Id))
                .GroupBy(p => p.Id)
                .Select(g => g.First())
                .ToList();

                ViewBag.UserRole = "Doctor";
                ViewBag.DoctorName = currentDoctor.Name;
                ViewBag.MyPatientsCount = patients.Count();
            }
            else
            {
                patients = Enumerable.Empty<PatientDTO>();
            }

            if (!string.IsNullOrEmpty(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                patients = patients.Where(p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Email.ToLower().Contains(searchTerm) ||
                    p.Phone.Contains(searchTerm) ||
                    p.Id.ToString() == searchTerm
                ).ToList();
            }

            return View(patients);
        }


        [Authorize(Roles = "Admin,Doctor")]
        public async Task<IActionResult> Details(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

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

                if (!myPatientIds.Contains(id))
                {
                    TempData["Error"] = "You can only view your own patients.";
                    return RedirectToAction(nameof(Index));
                }
            }

            return View(patient);
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreatePatientDTO createPatientDTO)
        {
            if (ModelState.IsValid)
            {
                await _patientService.CreatePatientAsync(createPatientDTO);
                TempData["Success"] = "Patient created successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(createPatientDTO);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }

            var updateDto = new UpdatePatientDTO
            {
                Id = patient.Id,
                Name = patient.Name,
                DateOfBirth = patient.DateOfBirth,
                Gender = patient.Gender,
                Email = patient.Email,
                Phone = patient.Phone,
                Address = patient.Address,
                MedicalHistory = patient.MedicalHistory
            };

            return View(updateDto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id, UpdatePatientDTO updatePatientDTO)
        {
            if (id != updatePatientDTO.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _patientService.UpdatePatientAsync(updatePatientDTO);
                TempData["Success"] = "Patient updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(updatePatientDTO);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null)
            {
                return NotFound();
            }
            return View(patient);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _patientService.DeletePatientAsync(id);
            TempData["Success"] = "Patient deleted successfully!";
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> MedicalHistory(int id)
        {
            var patient = await _patientService.GetPatientByIdAsync(id);
            if (patient == null) return NotFound();

            if (User.IsInRole("Patient"))
            {
                var userEmail = User.Identity?.Name;
                if (patient.Email != userEmail)
                {
                    return Forbid(); 
                }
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

                var myAppointments = await _appointmentService.GetAppointmentsByDoctorAsync(currentDoctor.Id);
                var myPatientIds = myAppointments.Select(a => a.PatientId).Distinct().ToList();

                if (!myPatientIds.Contains(id))
                {
                    TempData["Error"] = "You can only view medical history of your own patients.";
                    return RedirectToAction(nameof(Index));
                }
            }

            var appointments = await _appointmentService.GetAppointmentsByPatientAsync(id);
            var prescriptions = await _prescriptionService.GetPrescriptionsByPatientAsync(id);
            var medicalRecords = await _medicalRecordService.GetRecordsByPatientAsync(id);

            ViewBag.Patient = patient;
            ViewBag.Appointments = appointments;
            ViewBag.Prescriptions = prescriptions;
            ViewBag.MedicalRecords = medicalRecords;

            return View();
        }

        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> MyHistory()
        {
            var userEmail = User.Identity?.Name;
            var allPatients = await _patientService.GetAllPatientsAsync();
            var currentPatient = allPatients.FirstOrDefault(p => p.Email == userEmail);

            if (currentPatient == null)
            {
                return NotFound("Patient profile not found.");
            }

            return RedirectToAction(nameof(MedicalHistory), new { id = currentPatient.Id });
        }
    }
}