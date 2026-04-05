//using MediNestHMS.Data;
//using MediNestHMS.Models;
//using MediNestHMS.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace MediNestHMS.Controllers
//{
//        [Authorize]
//        public class AppointmentsController : Controller
//        {
//            private readonly ApplicationDbContext _context;
//            private readonly UserManager<ApplicationUser> _userManager;
//            private readonly IEmailService _emailService;

//            public AppointmentsController(ApplicationDbContext context,
//                UserManager<ApplicationUser> userManager, IEmailService emailService)
//            {
//                _context = context;
//                _userManager = userManager;
//                _emailService = emailService;
//            }

//            // GET: Appointments
//            public async Task<IActionResult> Index()
//            {
//                var user = await _userManager.GetUserAsync(User);
//                var isDoctor = await _userManager.IsInRoleAsync(user, "Doctor");

//                IQueryable<Appointment> appointments;

//                if (isDoctor)
//                {
//                    appointments = _context.Appointments
//                        .Where(a => a.DoctorId == user.Id)
//                        .Include(a => a.Patient)
//                        .Include(a => a.Doctor);
//                }
//                else
//                {
//                    appointments = _context.Appointments
//                        .Where(a => a.PatientId == user.Id)
//                        .Include(a => a.Patient)
//                        .Include(a => a.Doctor);
//                }

//                return View(await appointments.OrderByDescending(a => a.CreatedAt).ToListAsync());
//            }

//            // GET: Appointments/Create
//            [Authorize(Roles = "Patient")]
//            public async Task<IActionResult> Create()
//            {
//                var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
//                ViewBag.Doctors = doctors.Select(d => new {
//                    Id = d.Id,
//                    Name = $"Dr. {d.FirstName} {d.LastName}" +
//                           (string.IsNullOrEmpty(d.Specialization) ? "" : $" - {d.Specialization}")
//                }).ToList();

//                return View();
//            }

//        // POST: Appointments/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Roles = "Patient")]
//        public async Task<IActionResult> Create([Bind("DoctorId,AppointmentDate,Reason")] Appointment appointment)
//        {
//            try
//            {
//                var user = await _userManager.GetUserAsync(User);
//                if (user == null)
//                {
//                    TempData["Error"] = "User not found. Please login again.";
//                    return RedirectToAction("Login", "Account");
//                }

//                // Add debugging information
//                Console.WriteLine($"Creating appointment for user: {user.Email}");
//                Console.WriteLine($"Doctor ID: {appointment.DoctorId}");
//                Console.WriteLine($"Appointment Date: {appointment.AppointmentDate}");
//                Console.WriteLine($"Reason: {appointment.Reason}");

//                if (ModelState.IsValid)
//                {
//                    appointment.PatientId = user.Id;
//                    appointment.Status = AppointmentStatus.Pending;
//                    appointment.CreatedAt = DateTime.Now;

//                    _context.Add(appointment);
//                    var result = await _context.SaveChangesAsync();

//                    Console.WriteLine($"SaveChanges result: {result} rows affected");

//                    TempData["Success"] = "Appointment request submitted successfully!";
//                    return RedirectToAction(nameof(Index));
//                }
//                else
//                {
//                    // Log validation errors
//                    foreach (var error in ModelState)
//                    {
//                        Console.WriteLine($"Validation error in {error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error creating appointment: {ex.Message}");
//                TempData["Error"] = "An error occurred while creating the appointment. Please try again.";
//            }

//            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
//            ViewBag.Doctors = doctors.Select(d => new {
//                Id = d.Id,
//                Name = $"Dr. {d.FirstName} {d.LastName}" +
//                       (string.IsNullOrEmpty(d.Specialization) ? "" : $" - {d.Specialization}")
//            }).ToList();

//            return View(appointment);
//        }

//        // POST: Appointments/Accept/5
//        [HttpPost]
//            [ValidateAntiForgeryToken]
//            [Authorize(Roles = "Doctor")]
//            public async Task<IActionResult> Accept(int id, string notes = "")
//            {
//                var appointment = await _context.Appointments
//                    .Include(a => a.Patient)
//                    .Include(a => a.Doctor)
//                    .FirstOrDefaultAsync(a => a.Id == id);

//                if (appointment == null)
//                    return NotFound();

//                var user = await _userManager.GetUserAsync(User);
//                if (appointment.DoctorId != user.Id)
//                    return Forbid();

//                appointment.Status = AppointmentStatus.Accepted;
//                appointment.Notes = notes;

//                _context.Update(appointment);
//                await _context.SaveChangesAsync();

//                // Send email notification
//                await _emailService.SendAppointmentStatusEmailAsync(
//                    appointment.Patient.Email,
//                    $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
//                    $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
//                    appointment.AppointmentDate,
//                    "Accepted",
//                    notes
//                );

//                TempData["Success"] = "Appointment accepted and patient notified!";
//                return RedirectToAction(nameof(Index));
//            }

//            // POST: Appointments/Reject/5
//            [HttpPost]
//            [ValidateAntiForgeryToken]
//            [Authorize(Roles = "Doctor")]
//            public async Task<IActionResult> Reject(int id, string notes = "")
//            {
//                var appointment = await _context.Appointments
//                    .Include(a => a.Patient)
//                    .Include(a => a.Doctor)
//                    .FirstOrDefaultAsync(a => a.Id == id);

//                if (appointment == null)
//                    return NotFound();

//                var user = await _userManager.GetUserAsync(User);
//                if (appointment.DoctorId != user.Id)
//                    return Forbid();

//                appointment.Status = AppointmentStatus.Rejected;
//                appointment.Notes = notes;

//                _context.Update(appointment);
//                await _context.SaveChangesAsync();

//                // Send email notification
//                await _emailService.SendAppointmentStatusEmailAsync(
//                    appointment.Patient.Email,
//                    $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
//                    $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
//                    appointment.AppointmentDate,
//                    "Rejected",
//                    notes
//                );

//                TempData["Success"] = "Appointment rejected and patient notified!";
//                return RedirectToAction(nameof(Index));
//            }
//        }
//    }

//using MediNestHMS.Data;
//using MediNestHMS.Models;
//using MediNestHMS.Services;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace MediNestHMS.Controllers
//{
//    [Authorize]
//    public class AppointmentsController : Controller
//    {
//        private readonly ApplicationDbContext _context;
//        private readonly UserManager<ApplicationUser> _userManager;
//        private readonly IEmailService _emailService;

//        public AppointmentsController(ApplicationDbContext context,
//            UserManager<ApplicationUser> userManager, IEmailService emailService)
//        {
//            _context = context;
//            _userManager = userManager;
//            _emailService = emailService;
//        }

//        // GET: Appointments
//        public async Task<IActionResult> Index()
//        {
//            var user = await _userManager.GetUserAsync(User);
//            var isDoctor = await _userManager.IsInRoleAsync(user, "Doctor");

//            IQueryable<Appointment> appointments;

//            if (isDoctor)
//            {
//                appointments = _context.Appointments
//                    .Where(a => a.DoctorId == user.Id)
//                    .Include(a => a.Patient)
//                    .Include(a => a.Doctor);
//            }
//            else
//            {
//                appointments = _context.Appointments
//                    .Where(a => a.PatientId == user.Id)
//                    .Include(a => a.Patient)
//                    .Include(a => a.Doctor);
//            }

//            return View(await appointments.OrderByDescending(a => a.CreatedAt).ToListAsync());
//        }

//        // GET: Appointments/Create
//        [Authorize(Roles = "Patient")]
//        public async Task<IActionResult> Create()
//        {
//            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
//            ViewBag.Doctors = doctors.Select(d => new {
//                Id = d.Id,
//                Name = $"Dr. {d.FirstName} {d.LastName}" +
//                       (string.IsNullOrEmpty(d.Specialization) ? "" : $" - {d.Specialization}")
//            }).ToList();

//            return View();
//        }

//        // POST: Appointments/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Roles = "Patient")]
//        public async Task<IActionResult> Create([Bind("DoctorId,AppointmentDate,Reason")] Appointment appointment)
//        {
//            try
//            {
//                var user = await _userManager.GetUserAsync(User);
//                if (user == null)
//                {
//                    TempData["Error"] = "User not found. Please login again.";
//                    return RedirectToAction("Login", "Account");
//                }

//                // Add debugging information
//                Console.WriteLine($"Creating appointment for user: {user.Email}");
//                Console.WriteLine($"Doctor ID: {appointment.DoctorId}");
//                Console.WriteLine($"Appointment Date: {appointment.AppointmentDate}");
//                Console.WriteLine($"Reason: {appointment.Reason}");

//                if (ModelState.IsValid)
//                {
//                    appointment.PatientId = user.Id;
//                    appointment.Status = AppointmentStatus.Pending;
//                    appointment.CreatedAt = DateTime.Now;

//                    _context.Add(appointment);
//                    var result = await _context.SaveChangesAsync();

//                    Console.WriteLine($"SaveChanges result: {result} rows affected");

//                    TempData["Success"] = "Appointment request submitted successfully!";
//                    return RedirectToAction(nameof(Index));
//                }
//                else
//                {
//                    // Log validation errors
//                    foreach (var error in ModelState)
//                    {
//                        Console.WriteLine($"Validation error in {error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Console.WriteLine($"Error creating appointment: {ex.Message}");
//                TempData["Error"] = "An error occurred while creating the appointment. Please try again.";
//            }

//            var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
//            ViewBag.Doctors = doctors.Select(d => new {
//                Id = d.Id,
//                Name = $"Dr. {d.FirstName} {d.LastName}" +
//                       (string.IsNullOrEmpty(d.Specialization) ? "" : $" - {d.Specialization}")
//            }).ToList();

//            return View(appointment);
//        }

//        // POST: Appointments/Accept/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Roles = "Doctor")]
//        public async Task<IActionResult> Accept(int id, string notes = "")
//        {
//            var appointment = await _context.Appointments
//                .Include(a => a.Patient)
//                .Include(a => a.Doctor)
//                .FirstOrDefaultAsync(a => a.Id == id);

//            if (appointment == null)
//                return NotFound();

//            var user = await _userManager.GetUserAsync(User);
//            if (appointment.DoctorId != user.Id)
//                return Forbid();

//            appointment.Status = AppointmentStatus.Accepted;
//            appointment.Notes = notes;

//            _context.Update(appointment);
//            await _context.SaveChangesAsync();

//            // Send email notification
//            await _emailService.SendAppointmentStatusEmailAsync(
//                appointment.Patient.Email,
//                $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
//                $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
//                appointment.AppointmentDate,
//                "Accepted",
//                notes
//            );

//            TempData["Success"] = "Appointment accepted and patient notified!";
//            return RedirectToAction(nameof(Index));
//        }

//        // POST: Appointments/Reject/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        [Authorize(Roles = "Doctor")]
//        public async Task<IActionResult> Reject(int id, string notes = "")
//        {
//            var appointment = await _context.Appointments
//                .Include(a => a.Patient)
//                .Include(a => a.Doctor)
//                .FirstOrDefaultAsync(a => a.Id == id);

//            if (appointment == null)
//                return NotFound();

//            var user = await _userManager.GetUserAsync(User);
//            if (appointment.DoctorId != user.Id)
//                return Forbid();

//            appointment.Status = AppointmentStatus.Rejected;
//            appointment.Notes = notes;

//            _context.Update(appointment);
//            await _context.SaveChangesAsync();

//            // Send email notification
//            await _emailService.SendAppointmentStatusEmailAsync(
//                appointment.Patient.Email,
//                $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
//                $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
//                appointment.AppointmentDate,
//                "Rejected",
//                notes
//            );

//            TempData["Success"] = "Appointment rejected and patient notified!";
//            return RedirectToAction(nameof(Index));
//        }
//    }
//}

using MediNestHMS.Data;
using MediNestHMS.Models;
using MediNestHMS.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MediNestHMS.Controllers
{
    [Authorize]
    public class AppointmentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly ILogger<AppointmentsController> _logger;

        public AppointmentsController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IEmailService emailService,
            ILogger<AppointmentsController> logger)
        {
            _context = context;
            _userManager = userManager;
            _emailService = emailService;
            _logger = logger;
        }

        // GET: Appointments
        public async Task<IActionResult> Index()
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["Error"] = "User not found. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                var isDoctor = await _userManager.IsInRoleAsync(user, "Doctor");

                IQueryable<Appointment> appointments;

                if (isDoctor)
                {
                    appointments = _context.Appointments
                        .Where(a => a.DoctorId == user.Id)
                        .Include(a => a.Patient)
                        .Include(a => a.Doctor);
                }
                else
                {
                    appointments = _context.Appointments
                        .Where(a => a.PatientId == user.Id)
                        .Include(a => a.Patient)
                        .Include(a => a.Doctor);
                }

                return View(await appointments.OrderByDescending(a => a.CreatedAt).ToListAsync());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving appointments");
                TempData["Error"] = "Error retrieving appointments. Please try again.";
                return View(new List<Appointment>());
            }
        }

        // GET: Appointments/Create
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> Create()
        {
            try
            {
                await PopulateDoctorsDropdown();
                return View(new Appointment { AppointmentDate = DateTime.Today.AddDays(1) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create appointment page");
                TempData["Error"] = "Error loading the page. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Patient")]
        public async Task<IActionResult> Create([Bind("DoctorId,AppointmentDate,Reason")] Appointment appointment)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);
                if (user == null)
                {
                    TempData["Error"] = "User not found. Please login again.";
                    return RedirectToAction("Login", "Account");
                }

                // Set PatientId before validation
                appointment.PatientId = user.Id;

                // Remove PatientId from ModelState since we set it manually
                ModelState.Remove("PatientId");

                // Additional validation
                if (appointment.AppointmentDate <= DateTime.Now)
                {
                    ModelState.AddModelError("AppointmentDate", "Appointment date must be in the future.");
                }

                // Check if doctor exists
                if (!string.IsNullOrEmpty(appointment.DoctorId))
                {
                    var doctor = await _userManager.FindByIdAsync(appointment.DoctorId);
                    if (doctor == null || !await _userManager.IsInRoleAsync(doctor, "Doctor"))
                    {
                        ModelState.AddModelError("DoctorId", "Selected doctor is not valid.");
                    }
                }

                // Check for existing appointment at the same time
                if (!string.IsNullOrEmpty(appointment.DoctorId))
                {
                    var existingAppointment = await _context.Appointments
                        .FirstOrDefaultAsync(a => a.DoctorId == appointment.DoctorId &&
                                                a.AppointmentDate == appointment.AppointmentDate &&
                                                a.Status == AppointmentStatus.Accepted);

                    if (existingAppointment != null)
                    {
                        ModelState.AddModelError("AppointmentDate", "This time slot is already booked with the selected doctor.");
                    }
                }

                _logger.LogInformation($"Creating appointment for user: {user.Email}, Doctor ID: {appointment.DoctorId}, Date: {appointment.AppointmentDate}");

                if (ModelState.IsValid)
                {
                    appointment.Status = AppointmentStatus.Pending;
                    appointment.CreatedAt = DateTime.Now;

                    _context.Add(appointment);
                    var result = await _context.SaveChangesAsync();

                    _logger.LogInformation($"Appointment created successfully. Rows affected: {result}");

                    TempData["Success"] = "Appointment request submitted successfully!";
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    // Log validation errors
                    foreach (var error in ModelState)
                    {
                        _logger.LogWarning($"Validation error in {error.Key}: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating appointment");
                TempData["Error"] = "An error occurred while creating the appointment. Please try again.";
            }

            // Repopulate dropdown for the view
            await PopulateDoctorsDropdown();
            return View(appointment);
        }

        // GET: Appointments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
                return NotFound();

            var appointment = await _context.Appointments
                .Include(a => a.Patient)
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (appointment == null)
                return NotFound();

            var user = await _userManager.GetUserAsync(User);
            if (appointment.PatientId != user.Id && appointment.DoctorId != user.Id)
                return Forbid();

            return View(appointment);
        }

        // POST: Appointments/Accept/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Accept(int id, string notes = "")
        {
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (appointment == null)
                    return NotFound();

                var user = await _userManager.GetUserAsync(User);
                if (appointment.DoctorId != user.Id)
                    return Forbid();

                appointment.Status = AppointmentStatus.Accepted;
                appointment.Notes = notes;

                _context.Update(appointment);
                await _context.SaveChangesAsync();

                // Send email notification
                try
                {
                    await _emailService.SendAppointmentStatusEmailAsync(
                        appointment.Patient.Email,
                        $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
                        $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
                        appointment.AppointmentDate,
                        "Accepted",
                        notes
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send email notification for accepted appointment");
                    // Continue execution - don't fail the entire operation due to email issues
                }

                TempData["Success"] = "Appointment accepted and patient notified!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error accepting appointment");
                TempData["Error"] = "Error accepting appointment. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Appointments/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Doctor")]
        public async Task<IActionResult> Reject(int id, string notes = "")
        {
            try
            {
                var appointment = await _context.Appointments
                    .Include(a => a.Patient)
                    .Include(a => a.Doctor)
                    .FirstOrDefaultAsync(a => a.Id == id);

                if (appointment == null)
                    return NotFound();

                var user = await _userManager.GetUserAsync(User);
                if (appointment.DoctorId != user.Id)
                    return Forbid();

                appointment.Status = AppointmentStatus.Rejected;
                appointment.Notes = notes;

                _context.Update(appointment);
                await _context.SaveChangesAsync();

                // Send email notification
                try
                {
                    await _emailService.SendAppointmentStatusEmailAsync(
                        appointment.Patient.Email,
                        $"{appointment.Patient.FirstName} {appointment.Patient.LastName}",
                        $"{appointment.Doctor.FirstName} {appointment.Doctor.LastName}",
                        appointment.AppointmentDate,
                        "Rejected",
                        notes
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to send email notification for rejected appointment");
                    // Continue execution
                }

                TempData["Success"] = "Appointment rejected and patient notified!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rejecting appointment");
                TempData["Error"] = "Error rejecting appointment. Please try again.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task PopulateDoctorsDropdown()
        {
            try
            {
                var doctors = await _userManager.GetUsersInRoleAsync("Doctor");
                _logger.LogInformation($"Found {doctors.Count} doctors in the system");

                var doctorList = doctors.Select(d => new {
                    Id = d.Id,
                    Name = $"Dr. {d.FirstName} {d.LastName}" +
                           (string.IsNullOrEmpty(d.Specialization) ? "" : $" - {d.Specialization}")
                }).ToList();

                ViewBag.DoctorId = new SelectList(doctorList, "Id", "Name");

                // Also set a simple list for debugging
                ViewBag.Doctors = doctorList;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error populating doctors dropdown");
                ViewBag.DoctorId = new SelectList(new List<object>(), "Id", "Name");
                ViewBag.Doctors = new List<object>();
            }
        }
    }
}