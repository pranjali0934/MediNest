namespace MediNestHMS.Services
{
    public interface IEmailService
    {
        Task SendAppointmentStatusEmailAsync(string toEmail, string patientName, string doctorName,
            DateTime appointmentDate, string status, string reason = null);
    }
}
