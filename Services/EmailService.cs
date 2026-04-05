//using static MediNestHMS.Services.EmailService;
//using System.Net.Mail;
//using System.Net;

//namespace MediNestHMS.Services
//{
//    public class EmailService : IEmailService
//    {
//        private readonly IConfiguration _configuration;

//        public EmailService(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        public async Task SendAppointmentStatusEmailAsync(string toEmail, string patientName,
//            string doctorName, DateTime appointmentDate, string status, string reason = null)
//        {
//            try
//            {
//                var fromEmail = _configuration["EmailSettings:FromEmail"];
//                var fromPassword = _configuration["EmailSettings:FromPassword"];
//                var smtpHost = _configuration["EmailSettings:SmtpHost"];
//                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"]);

//                var subject = status == "Accepted" ? "Appointment Confirmed" : "Appointment Update";
//                var body = GenerateEmailBody(patientName, doctorName, appointmentDate, status, reason);

//                using var client = new SmtpClient(smtpHost, smtpPort)
//                {
//                    EnableSsl = true,
//                    Credentials = new NetworkCredential(fromEmail, fromPassword)
//                };

//                var message = new MailMessage(fromEmail, toEmail, subject, body)
//                {
//                    IsBodyHtml = true
//                };

//                await client.SendMailAsync(message);
//            }
//            catch (Exception ex)
//            {
//                // Log error - in production, use proper logging
//                Console.WriteLine($"Email sending failed: {ex.Message}");
//            }
//        }

//        private string GenerateEmailBody(string patientName, string doctorName,
//            DateTime appointmentDate, string status, string reason)
//        {
//            var statusMessage = status == "Accepted"
//                ? "Your appointment has been confirmed!"
//                : "Unfortunately, your appointment has been declined.";

//            var reasonSection = !string.IsNullOrEmpty(reason)
//                ? $"<p><strong>Note:</strong> {reason}</p>"
//                : "";

//            return $@"
//                <html>
//                <body>
//                    <h2>Appointment Update</h2>
//                    <p>Dear {patientName},</p>
//                    <p>{statusMessage}</p>
//                    <h3>Appointment Details:</h3>
//                    <ul>
//                        <li><strong>Doctor:</strong> Dr. {doctorName}</li>
//                        <li><strong>Date & Time:</strong> {appointmentDate:dddd, MMMM dd, yyyy 'at' hh:mm tt}</li>
//                        <li><strong>Status:</strong> {status}</li>
//                    </ul>
//                    {reasonSection}
//                    <p>Thank you for using our appointment booking system.</p>
//                </body>
//                </html>";
//        }
//    }
//}

//using System.Net.Mail;
//using System.Net;

//namespace MediNestHMS.Services
//{
//    public class EmailService : IEmailService
//    {
//        private readonly IConfiguration _configuration;
//        private readonly ILogger<EmailService> _logger;

//        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
//        {
//            _configuration = configuration;
//            _logger = logger;
//        }

//        public async Task SendAppointmentStatusEmailAsync(string toEmail, string patientName,
//            string doctorName, DateTime appointmentDate, string status, string reason = null)
//        {
//            try
//            {
//                _logger.LogInformation($"Attempting to send email to: {toEmail}");

//                var fromEmail = _configuration["EmailSettings:FromEmail"];
//                var fromPassword = _configuration["EmailSettings:FromPassword"];
//                var smtpHost = _configuration["EmailSettings:SmtpHost"];
//                var smtpPortString = _configuration["EmailSettings:SmtpPort"];

//                // Validate configuration
//                if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(fromPassword) ||
//                    string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpPortString))
//                {
//                    _logger.LogError("Email configuration is incomplete");
//                    throw new InvalidOperationException("Email configuration is incomplete");
//                }

//                if (!int.TryParse(smtpPortString, out int smtpPort))
//                {
//                    _logger.LogError($"Invalid SMTP port: {smtpPortString}");
//                    throw new InvalidOperationException($"Invalid SMTP port: {smtpPortString}");
//                }

//                var subject = status == "Accepted" ? "Appointment Confirmed ✅" : "Appointment Update 📅";
//                var body = GenerateEmailBody(patientName, doctorName, appointmentDate, status, reason);

//                _logger.LogInformation($"Email config - Host: {smtpHost}, Port: {smtpPort}, From: {fromEmail}");

//                using var client = new SmtpClient(smtpHost, smtpPort)
//                {
//                    EnableSsl = true,
//                    Credentials = new NetworkCredential(fromEmail, fromPassword),
//                    DeliveryMethod = SmtpDeliveryMethod.Network,
//                    UseDefaultCredentials = false
//                };

//                using var message = new MailMessage(fromEmail, toEmail, subject, body)
//                {
//                    IsBodyHtml = true
//                };

//                // Add additional headers
//                message.Headers.Add("X-Priority", "1");
//                message.Headers.Add("X-MSMail-Priority", "High");

//                _logger.LogInformation($"Sending email to {toEmail} with subject: {subject}");

//                await client.SendMailAsync(message);

//                _logger.LogInformation($"Email sent successfully to {toEmail}");
//            }
//            catch (SmtpException smtpEx)
//            {
//                _logger.LogError(smtpEx, $"SMTP error sending email to {toEmail}: {smtpEx.Message}");
//                throw new InvalidOperationException($"Email sending failed: {smtpEx.Message}", smtpEx);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $"General error sending email to {toEmail}: {ex.Message}");
//                throw new InvalidOperationException($"Email sending failed: {ex.Message}", ex);
//            }
//        }

//        private string GenerateEmailBody(string patientName, string doctorName,
//            DateTime appointmentDate, string status, string reason)
//        {
//            var statusColor = status == "Accepted" ? "#28a745" : "#dc3545";
//            var statusIcon = status == "Accepted" ? "✅" : "❌";
//            var statusMessage = status == "Accepted"
//                ? "Great news! Your appointment has been confirmed!"
//                : "We regret to inform you that your appointment request has been declined.";

//            var reasonSection = !string.IsNullOrEmpty(reason)
//                ? $@"
//                    <div style='background-color: #f8f9fa; padding: 15px; border-radius: 5px; margin: 15px 0;'>
//                        <p style='margin: 0;'><strong>📝 Note from Doctor:</strong></p>
//                        <p style='margin: 5px 0 0 0;'>{reason}</p>
//                    </div>"
//                : "";

//            return $@"
//                <!DOCTYPE html>
//                <html>
//                <head>
//                    <meta charset='utf-8'>
//                    <title>Appointment Update</title>
//                </head>
//                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px;'>
//                    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 10px 10px 0 0; text-align: center;'>
//                        <h1 style='margin: 0; font-size: 24px;'>🏥 MediNest HMS</h1>
//                        <p style='margin: 5px 0 0 0;'>Appointment Update Notification</p>
//                    </div>

//                    <div style='background: white; padding: 30px; border: 1px solid #ddd; border-radius: 0 0 10px 10px;'>
//                        <h2 style='color: {statusColor}; margin-top: 0;'>{statusIcon} Appointment {status}</h2>

//                        <p style='font-size: 16px;'>Dear <strong>{patientName}</strong>,</p>

//                        <p style='font-size: 16px;'>{statusMessage}</p>

//                        <div style='background-color: #f1f3f4; padding: 20px; border-radius: 8px; margin: 20px 0;'>
//                            <h3 style='color: #333; margin-top: 0;'>📋 Appointment Details</h3>
//                            <table style='width: 100%; border-collapse: collapse;'>
//                                <tr>
//                                    <td style='padding: 8px 0; font-weight: bold; color: #555;'>👨‍⚕️ Doctor:</td>
//                                    <td style='padding: 8px 0;'>{doctorName}</td>
//                                </tr>
//                                <tr>
//                                    <td style='padding: 8px 0; font-weight: bold; color: #555;'>📅 Date & Time:</td>
//                                    <td style='padding: 8px 0;'>{appointmentDate:dddd, MMMM dd, yyyy 'at' hh:mm tt}</td>
//                                </tr>
//                                <tr>
//                                    <td style='padding: 8px 0; font-weight: bold; color: #555;'>📊 Status:</td>
//                                    <td style='padding: 8px 0; color: {statusColor}; font-weight: bold;'>{status}</td>
//                                </tr>
//                            </table>
//                        </div>

//                        {reasonSection}

//                        {(status == "Accepted" ?
//                            @"<div style='background-color: #d4edda; border: 1px solid #c3e6cb; color: #155724; padding: 15px; border-radius: 5px; margin: 20px 0;'>
//                                <p style='margin: 0;'><strong>📝 Important Reminders:</strong></p>
//                                <ul style='margin: 10px 0 0 20px;'>
//                                    <li>Please arrive 15 minutes early</li>
//                                    <li>Bring a valid ID and insurance card</li>
//                                    <li>Bring any relevant medical documents</li>
//                                </ul>
//                            </div>" : "")}

//                        <hr style='border: none; height: 1px; background-color: #eee; margin: 30px 0;'>

//                        <p style='color: #666; font-size: 14px; text-align: center;'>
//                            Thank you for choosing MediNest HMS for your healthcare needs.<br>
//                            If you have any questions, please contact us at support@medinest.com
//                        </p>
//                    </div>
//                </body>
//                </html>";
//        }

//        // Test method to verify email configuration
//        public async Task<bool> TestEmailConfigurationAsync()
//        {
//            try
//            {
//                var fromEmail = _configuration["EmailSettings:FromEmail"];
//                await SendAppointmentStatusEmailAsync(
//                    fromEmail,
//                    "Test Patient",
//                    "Test Doctor",
//                    DateTime.Now.AddDays(1),
//                    "Accepted",
//                    "This is a test email to verify configuration."
//                );
//                return true;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Email configuration test failed");
//                return false;
//            }
//        }
//    }
//}

using System.Net.Mail;
using System.Net;

namespace MediNestHMS.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAppointmentStatusEmailAsync(string toEmail, string patientName,
            string doctorName, DateTime appointmentDate, string status, string reason = null)
        {
            try
            {
                _logger.LogInformation($"Attempting to send email to: {toEmail}");

                // Fixed configuration reading - use correct property names
                var fromEmail = _configuration["EmailSettings:FromEmail"];
                var fromPassword = _configuration["EmailSettings:Password"]; // Changed from FromPassword to Password
                var smtpHost = _configuration["EmailSettings:Host"]; // Changed from SmtpHost to Host  
                var smtpPortString = _configuration["EmailSettings:Port"]; // Changed from SmtpPort to Port

                // Validate configuration
                if (string.IsNullOrEmpty(fromEmail) || string.IsNullOrEmpty(fromPassword) ||
                    string.IsNullOrEmpty(smtpHost) || string.IsNullOrEmpty(smtpPortString))
                {
                    _logger.LogError("Email configuration is incomplete");
                    _logger.LogError($"FromEmail: {fromEmail}, Password: {(string.IsNullOrEmpty(fromPassword) ? "MISSING" : "PROVIDED")}, Host: {smtpHost}, Port: {smtpPortString}");
                    throw new InvalidOperationException("Email configuration is incomplete");
                }

                if (!int.TryParse(smtpPortString, out int smtpPort))
                {
                    _logger.LogError($"Invalid SMTP port: {smtpPortString}");
                    throw new InvalidOperationException($"Invalid SMTP port: {smtpPortString}");
                }

                var subject = status == "Accepted" ? "Appointment Confirmed ✅" : "Appointment Update 📅";
                var body = GenerateEmailBody(patientName, doctorName, appointmentDate, status, reason);

                _logger.LogInformation($"Email config - Host: {smtpHost}, Port: {smtpPort}, From: {fromEmail}");

                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    EnableSsl = true,
                    Credentials = new NetworkCredential(fromEmail, fromPassword),
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Timeout = 30000 // 30 seconds timeout
                };

                using var message = new MailMessage(fromEmail, toEmail, subject, body)
                {
                    IsBodyHtml = true
                };

                // Add additional headers
                message.Headers.Add("X-Priority", "1");
                message.Headers.Add("X-MSMail-Priority", "High");

                _logger.LogInformation($"Sending email to {toEmail} with subject: {subject}");

                await client.SendMailAsync(message);

                _logger.LogInformation($"Email sent successfully to {toEmail}");
            }
            catch (SmtpException smtpEx)
            {
                _logger.LogError(smtpEx, $"SMTP error sending email to {toEmail}: {smtpEx.Message}");
                _logger.LogError($"SMTP Status Code: {smtpEx.StatusCode}");
                throw new InvalidOperationException($"Email sending failed: {smtpEx.Message}", smtpEx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"General error sending email to {toEmail}: {ex.Message}");
                throw new InvalidOperationException($"Email sending failed: {ex.Message}", ex);
            }
        }

        private string GenerateEmailBody(string patientName, string doctorName,
            DateTime appointmentDate, string status, string reason)
        {
            var statusColor = status == "Accepted" ? "#28a745" : "#dc3545";
            var statusIcon = status == "Accepted" ? "✅" : "❌";
            var statusMessage = status == "Accepted"
                ? "Great news! Your appointment has been confirmed!"
                : "We regret to inform you that your appointment request has been declined.";

            var reasonSection = !string.IsNullOrEmpty(reason)
                ? $@"
                    <div style='background-color: #f8f9fa; padding: 15px; border-radius: 5px; margin: 15px 0;'>
                        <p style='margin: 0;'><strong>📝 Note from Doctor:</strong></p>
                        <p style='margin: 5px 0 0 0;'>{reason}</p>
                    </div>"
                : "";

            return $@"
                <!DOCTYPE html>
                <html>
                <head>
                    <meta charset='utf-8'>
                    <title>Appointment Update</title>
                </head>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333; max-width: 600px; margin: 0 auto; padding: 20px;'>
                    <div style='background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 10px 10px 0 0; text-align: center;'>
                        <h1 style='margin: 0; font-size: 24px;'>🏥 MediNest HMS</h1>
                        <p style='margin: 5px 0 0 0;'>Appointment Update Notification</p>
                    </div>
                    
                    <div style='background: white; padding: 30px; border: 1px solid #ddd; border-radius: 0 0 10px 10px;'>
                        <h2 style='color: {statusColor}; margin-top: 0;'>{statusIcon} Appointment {status}</h2>
                        
                        <p style='font-size: 16px;'>Dear <strong>{patientName}</strong>,</p>
                        
                        <p style='font-size: 16px;'>{statusMessage}</p>
                        
                        <div style='background-color: #f1f3f4; padding: 20px; border-radius: 8px; margin: 20px 0;'>
                            <h3 style='color: #333; margin-top: 0;'>📋 Appointment Details</h3>
                            <table style='width: 100%; border-collapse: collapse;'>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold; color: #555;'>👨‍⚕️ Doctor:</td>
                                    <td style='padding: 8px 0;'>{doctorName}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold; color: #555;'>📅 Date & Time:</td>
                                    <td style='padding: 8px 0;'>{appointmentDate:dddd, MMMM dd, yyyy 'at' hh:mm tt}</td>
                                </tr>
                                <tr>
                                    <td style='padding: 8px 0; font-weight: bold; color: #555;'>📊 Status:</td>
                                    <td style='padding: 8px 0; color: {statusColor}; font-weight: bold;'>{status}</td>
                                </tr>
                            </table>
                        </div>
                        
                        {reasonSection}
                        
                        {(status == "Accepted" ?
                            @"<div style='background-color: #d4edda; border: 1px solid #c3e6cb; color: #155724; padding: 15px; border-radius: 5px; margin: 20px 0;'>
                                <p style='margin: 0;'><strong>📝 Important Reminders:</strong></p>
                                <ul style='margin: 10px 0 0 20px;'>
                                    <li>Please arrive 15 minutes early</li>
                                    <li>Bring a valid ID and insurance card</li>
                                    <li>Bring any relevant medical documents</li>
                                </ul>
                            </div>" : "")}
                        
                        <hr style='border: none; height: 1px; background-color: #eee; margin: 30px 0;'>
                        
                        <p style='color: #666; font-size: 14px; text-align: center;'>
                            Thank you for choosing MediNest HMS for your healthcare needs.<br>
                            If you have any questions, please contact us at support@medinest.com
                        </p>
                    </div>
                </body>
                </html>";
        }

        // Test method to verify email configuration
        public async Task<bool> TestEmailConfigurationAsync()
        {
            try
            {
                var fromEmail = _configuration["EmailSettings:FromEmail"];
                await SendAppointmentStatusEmailAsync(
                    fromEmail,
                    "Test Patient",
                    "Test Doctor",
                    DateTime.Now.AddDays(1),
                    "Accepted",
                    "This is a test email to verify configuration."
                );
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Email configuration test failed");
                return false;
            }
        }
    }
}