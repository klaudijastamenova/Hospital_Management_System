using HospitalManagementSystem.Domain.DTOs;
using HospitalManagementSystem.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Web.Controllers
{
    [Authorize(Roles = "Admin,Doctor")]
    public class DoctorsController : Controller
    {
        private readonly IDoctorService _doctorService;
        private readonly IDepartmentService _departmentService;

        public DoctorsController(IDoctorService doctorService, IDepartmentService departmentService)
        {
            _doctorService = doctorService;
            _departmentService = departmentService;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var doctors = await _doctorService.GetAllDoctorsAsync();
            return View(doctors);
        }

        [AllowAnonymous]
        public async Task<IActionResult> Details(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create()
        {
            ViewBag.Departments = await _departmentService.GetAllDepartmentsAsync();
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateDoctorDTO createDoctorDTO)
        {
            if (ModelState.IsValid)
            {
                await _doctorService.CreateDoctorAsync(createDoctorDTO);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Departments = await _departmentService.GetAllDepartmentsAsync();
            return View(createDoctorDTO);
        }


        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }

            var updateDto = new UpdateDoctorDTO
            {
                Id = doctor.Id,
                Name = doctor.Name,
                Specialty = doctor.Specialty,
                Email = doctor.Email,
                Phone = doctor.Phone,
                LicenseNumber = doctor.LicenseNumber,
                YearsOfExperience = doctor.YearsOfExperience,
                DepartmentId = doctor.DepartmentId
            };

            ViewBag.Departments = await _departmentService.GetAllDepartmentsAsync();
            return View(updateDto);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, UpdateDoctorDTO updateDoctorDTO)
        {
            if (id != updateDoctorDTO.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                await _doctorService.UpdateDoctorAsync(updateDoctorDTO);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Departments = await _departmentService.GetAllDepartmentsAsync();
            return View(updateDoctorDTO);
        }

        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var doctor = await _doctorService.GetDoctorByIdAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            return View(doctor);
        }

        [Authorize(Roles = "Admin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _doctorService.DeleteDoctorAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}