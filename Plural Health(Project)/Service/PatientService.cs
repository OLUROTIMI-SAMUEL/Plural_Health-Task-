using Microsoft.EntityFrameworkCore;
using Plural_Health_Project_.Data;
using Plural_Health_Project_.DTO;
using Plural_Health_Project_.Entity;
using Plural_Health_Project_.Helpers;
using Plural_Health_Project_.IService;

namespace Plural_Health_Project_.Service
{
    public class PatientService : IPatientService
    {

        private readonly ApplicationDbContext _context;

        public PatientService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<object> CreatePatientAsync(CreatePatientDto dto)
        {
            var facilityExists = await _context.Facilities
                .AnyAsync(f => f.Id == dto.FacilityId);

            if (!facilityExists)
                throw new ArgumentException("Invalid facility.");

            var exists = await _context.Patients.AnyAsync(p =>
                p.FacilityId == dto.FacilityId &&
                p.PatientCode == dto.PatientCode);

            if (exists)
                throw new InvalidOperationException("Patient with this code already exists.");

            var patient = new Patient
            {
                FacilityId = dto.FacilityId,
                PatientCode = dto.PatientCode,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                PhoneNumber = dto.PhoneNumber,
                Email = dto.Email
            };

            var wallet = new Wallet
            {
                Patient = patient,
                Balance = 0,
                Currency = "NGN"
            };

            _context.Patients.Add(patient);
            _context.Wallets.Add(wallet);

            await _context.SaveChangesAsync();

            return new
            {
                patient.Id,
                patient.PatientCode,
                patient.FirstName,
                patient.LastName
            };
        }

        public async Task<object> ScheduleAppointmentAsync(ScheduleAppointmentDto dto)
        {
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p =>
                    p.Id == dto.PatientId &&
                    p.FacilityId == dto.FacilityId);

            if (patient == null)
                throw new KeyNotFoundException("Patient not found.");

            var clinic = await _context.Clinics
                .FirstOrDefaultAsync(c =>
                    c.Id == dto.ClinicId &&
                    c.FacilityId == dto.FacilityId);

            if (clinic == null)
                throw new KeyNotFoundException("Clinic not found.");

            var conflict = await _context.Appointments.AnyAsync(a =>
                a.ClinicId == dto.ClinicId &&
                a.AppointmentDate == dto.AppointmentDate &&
                a.AppointmentTime == dto.AppointmentTime);

            if (conflict)
                throw new InvalidOperationException("Time slot already booked.");

            var appointment = new Appointment
            {
                FacilityId = dto.FacilityId,
                ClinicId = dto.ClinicId,
                PatientId = dto.PatientId,
                AppointmentDate = dto.AppointmentDate,
                AppointmentTime = dto.AppointmentTime,
                Status = AppointmentStatus.Scheduled
            };

            _context.Appointments.Add(appointment);
            await _context.SaveChangesAsync();

            return new
            {
                appointment.Id,
                appointment.AppointmentDate,
                appointment.AppointmentTime,
                appointment.Status
            };
        }

        public async Task<object> GetPatientByIdAsync(int patientId)
        {
            var patient = await _context.Patients
                .Include(p => p.Wallet)
                .FirstOrDefaultAsync(p => p.Id == patientId);

            if (patient == null)
                throw new KeyNotFoundException("Patient not found.");

            return new
            {
                patient.Id,
                patient.PatientCode,
                patient.FirstName,
                patient.LastName,
                patient.PhoneNumber,
                patient.Email,
                Wallet = new
                {
                    patient.Wallet.Balance,
                    patient.Wallet.Currency
                }
            };
        }

        public async Task<IEnumerable<object>> GetPatientAppointmentsAsync(int patientId)
        {
            var exists = await _context.Patients.AnyAsync(p => p.Id == patientId);
            if (!exists)
                throw new KeyNotFoundException("Patient not found.");

            return await _context.Appointments
                .AsNoTracking()
                .Include(a => a.Clinic)
                .Where(a => a.PatientId == patientId)
                .OrderByDescending(a => a.AppointmentDate)
                .ThenByDescending(a => a.AppointmentTime)
                .Select(a => new
                {
                    a.Id,
                    a.AppointmentDate,
                    a.AppointmentTime,
                    Status = a.Status.ToString(),
                    ClinicName = a.Clinic.Name
                })
                .ToListAsync();
        }

    }
}
