# Hospital Management System

A web app for managing a hospital: departments, doctors, patients, appointments and prescriptions. It has three roles, **Admin**, **Doctor** and **Patient**, and each role only sees its own data. Built with **ASP.NET Core MVC (.NET 8)**.

<img width="1888" height="885" alt="image" src="https://github.com/user-attachments/assets/4d792948-38b6-4fde-8461-35a855219bc2" />


## Features

- **Role-based dashboards.** Admin gets overall statistics. A Doctor sees today's schedule and their patients. A Patient sees their upcoming appointments.
- **Departments and doctors.** Anyone can browse them. Only the Admin can create, edit or delete them.
- **Patients.** The patient list can be searched by name, email, phone or ID. A doctor sees only their own patients.
- **Appointments.** Booking uses 30-minute slots from 08:00 to 16:00. A doctor can't be double-booked. Statuses are `Scheduled`, `Completed` and `Cancelled`.
- **Prescriptions.** Each prescription is linked to a patient, a doctor and an appointment.
- **Drug search.** The app looks up drug information through the [openFDA API](https://open.fda.gov/apis/drug/label/) and can start a prescription straight from the results.
- **Medical history.** One page shows a patient's appointments, prescriptions and medical records.

<img width="1885" height="928" alt="image" src="https://github.com/user-attachments/assets/215aea00-3c81-4a3f-ae80-cd1923ffc1f7" />


## Tech Stack

ASP.NET Core MVC (.NET 8) · Entity Framework Core 8 · SQL Server LocalDB · ASP.NET Core Identity · AutoMapper · Bootstrap 5

## Project Structure

```
HospitalManagementSystem.Domain       → entities and DTOs
HospitalManagementSystem.Repository   → DbContext, repositories, migrations
HospitalManagementSystem.Service      → business logic, AutoMapper, openFDA service
HospitalManagementSystem.Web          → controllers, views, Identity pages
```
<img width="1885" height="911" alt="image" src="https://github.com/user-attachments/assets/7223de55-097b-4c43-8580-9a1a80dee03b" />


## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/klaudijastamenova/Hospital_Management_System.git
   ```
2. Open `HospitalManagementSystem.sln` in Visual Studio 2022.
3. Set **HospitalManagementSystem.Web** as the startup project and press **F5**.

<img width="1876" height="915" alt="image" src="https://github.com/user-attachments/assets/a7d9abca-b989-4736-90fd-39ef94b3c17f" />


On first run, the database is created automatically. The roles, the Admin account and two sample departments are seeded at the same time.

**Default Admin:** `admin@hospital.com` / `Admin#12345`

##  Author

**Klaudija Stamenova**, [@klaudijastamenova](https://github.com/klaudijastamenova)
