using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MediNestHMS.Data;
using MediNestHMS.Models;
using MediNestHMS.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDefaultIdentity<ApplicationUser>(options => {
    options.SignIn.RequireConfirmedAccount = false;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = true;
    options.Password.RequiredLength = 6;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IEmailService, EmailService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();

// Seed roles and test users
using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

    try
    {
        // Create roles
        string[] roles = { "Doctor", "Patient" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
                logger.LogInformation($"Created role: {role}");
            }
        }

        // Create 2 test doctors
        var doctorsToCreate = new[]
        {
            new {
                Email = "dr.smith@hospital.com",
                FirstName = "John",
                LastName = "Smith",
                Specialization = "Cardiology",
                Password = "Doctor@123"
            },
            new {
                Email = "dr.johnson@hospital.com",
                FirstName = "Emily",
                LastName = "Johnson",
                Specialization = "Dermatology",
                Password = "Doctor@123"
            }
        };

        foreach (var doctorInfo in doctorsToCreate)
        {
            var existingDoctor = await userManager.FindByEmailAsync(doctorInfo.Email);
            if (existingDoctor == null)
            {
                var doctor = new ApplicationUser
                {
                    UserName = doctorInfo.Email,
                    Email = doctorInfo.Email,
                    EmailConfirmed = true,
                    FirstName = doctorInfo.FirstName,
                    LastName = doctorInfo.LastName,
                    Specialization = doctorInfo.Specialization
                };

                var result = await userManager.CreateAsync(doctor, doctorInfo.Password);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(doctor, "Doctor");
                    logger.LogInformation($"Created doctor: {doctorInfo.FirstName} {doctorInfo.LastName}");
                }
                else
                {
                    logger.LogError($"Failed to create doctor {doctorInfo.Email}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        // Create 1 test patient
        var patientEmail = "pjdave140@gmail.com";
        var existingPatient = await userManager.FindByEmailAsync(patientEmail);
        if (existingPatient == null)
        {
            var patient = new ApplicationUser
            {
                UserName = patientEmail,
                Email = patientEmail,
                EmailConfirmed = true,
                FirstName = "Parth",
                LastName = "Dave"
            };

            var result = await userManager.CreateAsync(patient, "Patient@123");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(patient, "Patient");
                logger.LogInformation($"Created patient: {patient.FirstName} {patient.LastName}");
            }
            else
            {
                logger.LogError($"Failed to create patient {patientEmail}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
            }
        }

        // Log the total count of users in each role
        var doctors = await userManager.GetUsersInRoleAsync("Doctor");
        var patients = await userManager.GetUsersInRoleAsync("Patient");
        logger.LogInformation($"Total Doctors: {doctors.Count}, Total Patients: {patients.Count}");
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Error during data seeding");
    }
}

app.Run();