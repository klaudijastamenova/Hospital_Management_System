using HospitalManagementSystem.Repository.Data;
using HospitalManagementSystem.Domain.DomainModels; 
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Web.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<RegisterModel> _logger;
        private readonly ApplicationDbContext _context; 

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            ApplicationDbContext context) 
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
            _context = context;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string ReturnUrl { get; set; } = string.Empty;

        public List<SelectListItem> Roles { get; set; } = new();

        public class InputModel
        {
            [Required]
            [Display(Name = "Full Name")]
            public string FullName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [Required]
            [StringLength(100, ErrorMessage = "The {0} must be at least {2} and at max {1} characters long.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Password")]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Confirm password")]
            [Compare("Password", ErrorMessage = "The password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;

            [Required]
            [Display(Name = "Register As")]
            public string SelectedRole { get; set; } = string.Empty;
        }

        public void OnGet(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? string.Empty;

            Roles = new List<SelectListItem>
            {
                new SelectListItem { Value = "Doctor", Text = "Doctor" },
                new SelectListItem { Value = "Patient", Text = "Patient" }
            };
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            ReturnUrl = returnUrl ?? string.Empty;
            returnUrl ??= Url.Content("~/");

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = Input.Email,
                    Email = Input.Email,
                    FullName = Input.FullName
                };

                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("User created a new Identity account.");
                    await _userManager.AddToRoleAsync(user, Input.SelectedRole);

                    if (Input.SelectedRole == "Patient")
                    {
                        var patient = new Patient
                        {
                            Name = Input.FullName,
                            Email = Input.Email
                        };
                        _context.Patients.Add(patient);
                    }
                    else if (Input.SelectedRole == "Doctor")
                    {
                        var doctor = new Doctor
                        {
                            Name = Input.FullName,
                            Email = Input.Email
                        };
                        _context.Doctors.Add(doctor);
                    }

                    await _context.SaveChangesAsync();

                    TempData["Success"] = "Account created successfully! Please log in.";
                    return RedirectToPage("Login");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            Roles = new List<SelectListItem>
            {
                new SelectListItem { Value = "Doctor", Text = "Doctor" },
                new SelectListItem { Value = "Patient", Text = "Patient" }
            };

            return Page();
        }
    }
}