using HospitalManagementSystem.Service.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagementSystem.Web.Controllers
{
    [Authorize]
    public class DrugsController : Controller
    {
        private readonly IDrugService _drugService;

        public DrugsController(IDrugService drugService)
        {
            _drugService = drugService;
        }

        public IActionResult Search()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SearchResults(string drugName)
        {
            if (string.IsNullOrWhiteSpace(drugName))
            {
                ModelState.AddModelError("", "Please enter a drug name");
                return View("Search");
            }

            var drugInfo = await _drugService.SearchDrugAsync(drugName);

            if (drugInfo == null)
            {
                ViewBag.Message = $"No information found for '{drugName}'. This drug may not be in the FDA database.";
                return View("Search");
            }

            return View("DrugDetails", drugInfo);
        }


        [HttpGet]
        public async Task<IActionResult> SearchDrugApi(string drugName)
        {
            if (string.IsNullOrWhiteSpace(drugName))
                return Json(new { success = false, message = "Drug name is required" });

            var drugInfo = await _drugService.SearchDrugAsync(drugName);

            if (drugInfo == null)
                return Json(new { success = false, message = "Drug not found" });

            return Json(new { success = true, data = drugInfo });
        }
    }
}