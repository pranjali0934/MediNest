# MediNest

A comprehensive Healthcare Management System (HMS) web application built with ASP.NET Core that enables seamless appointment management between patients and doctors with role-based authentication, real-time email notifications, and status tracking.

---

## 🌟 Features

### Patient Features
- **User Registration & Login** - Secure authentication for patient accounts
- **Book Appointments** - Easy-to-use interface to schedule doctor appointments
- **Appointment History** - View past and upcoming appointments
- **Real-time Notifications** - Email notifications for appointment confirmations and status updates
- **Profile Management** - Update personal health information
- **Track Status** - Real-time updates on appointment status

### Doctor Features
- **Doctor Registration & Login** - Dedicated authentication for healthcare professionals
- **Manage Requests** - View and manage patient appointment requests
- **Accept/Reject Appointments** - Approve or decline appointment requests
- **Schedule Management** - Organize and manage doctor availability
- **Patient List** - View all patients and their appointment history
- **Real-time Notifications** - Email notifications for appointment requests

### Admin Features
- **User Management** - Manage patient and doctor accounts
- **System Oversight** - Monitor all appointments and activities
- **Role-based Access Control** - Manage user permissions and roles

---

## 🛠️ Technology Stack

### Backend
- **Framework**: ASP.NET Core
- **Language**: C# (65.6%)
- **Database**: SQL Server (via Entity Framework Core)
- **Architecture**: MVC (Model-View-Controller)

### Frontend
- **Markup**: HTML (33.1%)
- **Styling**: CSS (1.1%)
- **Scripting**: JavaScript (0.2%)
- **Views**: Razor Views

### Services & Libraries
- **Authentication**: ASP.NET Core Identity
- **Email Service**: SMTP for email notifications
- **ORM**: Entity Framework Core
- **Migrations**: Database migrations for schema management

---

## 📁 Project Structure

```
MediNest/
├── Controllers/          # ASP.NET Core controllers handling HTTP requests
├── Models/              # Data models and entities
├── ViewModels/          # View-specific models for MVC views
├── Views/               # Razor view files for UI
├── Services/            # Business logic and service layer
├── Data/                # Database context and configurations
├── Migrations/          # Entity Framework Core migrations
├── Properties/          # Project properties and settings
├── wwwroot/             # Static files (CSS, JavaScript, images)
├── Program.cs           # Application startup configuration
├── appsettings.json     # Configuration settings
└── MediNestHMS.csproj   # Project file
```

---

## 🚀 Getting Started

### Prerequisites
- [.NET SDK 6.0 or later](https://dotnet.microsoft.com/en-us/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or higher)
- SMTP credentials for email notifications (Gmail, SendGrid, or similar)

### Installation

1. **Clone the Repository**
   ```bash
   git clone https://github.com/pranjali0934/MediNest.git
   cd MediNest
   ```

2. **Restore NuGet Packages**
   ```bash
   dotnet restore
   ```

3. **Configure Database Connection**
   - Open `appsettings.json` and update the connection string:
   ```json
   "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=MediNestDB;Trusted_Connection=true;"
   }
   ```

4. **Configure Email Service**
   - Update email settings in `appsettings.json`:
   ```json
   "EmailSettings": {
       "SmtpHost": "smtp.gmail.com",
       "SmtpPort": 587,
       "SenderEmail": "your-email@gmail.com",
       "SenderPassword": "your-app-password"
   }
   ```

5. **Apply Database Migrations**
   ```bash
   dotnet ef database update
   ```

6. **Run the Application**
   ```bash
   dotnet run
   ```
   - Navigate to `https://localhost:5001` (or the port shown in terminal)

---

## 🔐 Authentication & Authorization

### Role-Based Access Control
- **Patient Role**: Can book appointments, view personal history, receive notifications
- **Doctor Role**: Can manage appointment requests, set availability, view patient details
- **Admin Role**: Full system access for management and oversight

### Security Features
- Password hashing and validation
- Secure session management
- Role-based endpoint authorization
- CSRF protection on forms

---

## 📧 Email Notifications

The system sends automated email notifications for:
- **Patient Booking Confirmation** - When an appointment is successfully booked
- **Doctor Request Notification** - When a doctor receives a new appointment request
- **Appointment Approval** - When a doctor approves the appointment
- **Appointment Rejection** - When a doctor declines the appointment
- **Appointment Reminders** - Before scheduled appointments

---

## 📊 Database Schema

### Key Entities
- **User** - Base user information (inherited by Patient and Doctor)
- **Patient** - Patient-specific information and medical history
- **Doctor** - Doctor credentials, specialization, and availability
- **Appointment** - Appointment records with status tracking
- **AppointmentRequest** - Initial appointment booking requests

---

## 🎯 Key Workflows

### Patient Appointment Booking Flow
1. Patient logs in to their account
2. Searches for available doctors by specialization
3. Selects preferred date and time
4. Submits appointment request
5. Receives confirmation email
6. Tracks appointment status in real-time

### Doctor Appointment Management Flow
1. Doctor logs in to their account
2. Views pending appointment requests
3. Reviews patient details
4. Accepts or rejects the request
5. Patient receives notification
6. Manages approved appointments in calendar

---

## 🔧 Configuration

### appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Your_Connection_String"
  },
  "EmailSettings": {
    "SmtpHost": "smtp.gmail.com",
    "SmtpPort": 587,
    "EnableSSL": true,
    "SenderEmail": "your-email@example.com",
    "SenderPassword": "your-password"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

---

## 🚦 API Endpoints

### Authentication
- `POST /Account/Register` - User registration
- `POST /Account/Login` - User login
- `POST /Account/Logout` - User logout

### Patient Endpoints
- `GET /Appointment/Book` - Booking appointment form
- `POST /Appointment/Book` - Submit appointment request
- `GET /Appointment/MyAppointments` - View user appointments
- `GET /Patient/Profile` - View/edit patient profile

### Doctor Endpoints
- `GET /Doctor/Requests` - View appointment requests
- `POST /Doctor/AcceptRequest/{id}` - Accept appointment request
- `POST /Doctor/RejectRequest/{id}` - Reject appointment request
- `GET /Doctor/Schedule` - View doctor schedule
- `POST /Doctor/UpdateAvailability` - Update availability

---

## 📈 Future Enhancements

- Video consultation integration
- SMS notifications in addition to email
- Payment gateway integration
- Prescription management
- Patient health records (EHR)
- Advanced analytics and reporting
- Mobile app (iOS/Android)
- Multi-language support
- Appointment rescheduling and cancellation
- Doctor ratings and reviews

---

## 🐛 Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string format
- Ensure database user has proper permissions

### Email Notification Failures
- Verify SMTP credentials
- Enable "Less secure app access" for Gmail (if using Gmail)
- Check firewall settings for SMTP port (usually 587)

### Migration Issues
```bash
# Rollback last migration
dotnet ef migrations remove

# Reset database
dotnet ef database drop
dotnet ef database update
```

---

## 📝 License

This project is open source and available under the [MIT License](LICENSE).

---

## 👨‍💻 Author

**Pranjali**  
GitHub: [@pranjali0934](https://github.com/pranjali0934)

---

## 📧 Contact & Support

For issues, suggestions, or questions:
- Open an issue on [GitHub Issues](https://github.com/pranjali0934/MediNest/issues)
- Contact the developer via GitHub

---

## 🤝 Contributing

Contributions are welcome! Please follow these steps:
1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

---

## 📚 Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [ASP.NET Core Identity](https://docs.microsoft.com/en-us/aspnet/core/security/authentication/identity)
- [ASP.NET Core Security](https://docs.microsoft.com/en-us/aspnet/core/security/)

---

## ⭐ Show Your Support

If you find this project helpful, please consider:
- Starring the repository
- Sharing it with others
- Contributing improvements
- Providing feedback

---

**Last Updated**: April 2026  
**Status**: Active Development
