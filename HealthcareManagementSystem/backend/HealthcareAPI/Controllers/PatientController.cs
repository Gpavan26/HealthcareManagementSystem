using HealthcareAPI.DTOs;
using HealthcareAPI.Hubs;
using HealthcareAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HealthcareAPI.Controllers
{
    [ApiController]
    [Route("api/patient")]
    [Authorize(Roles = "Patient")]
    public class PatientController : BaseApiController
    {
        private readonly ProfileRepository _profiles;
        private readonly AppointmentRepository _appointments;
        private readonly PrescriptionRepository _prescriptions;
        private readonly LabOrderRepository _labOrders;
        private readonly VitalRepository _vitals;
        private readonly AuditLogRepository _audit;
        private readonly IHubContext<ClinicalHub> _hub;

        public PatientController(ProfileRepository profiles, AppointmentRepository appointments, PrescriptionRepository prescriptions,
            LabOrderRepository labOrders, VitalRepository vitals, AuditLogRepository audit, IHubContext<ClinicalHub> hub)
        {
            _profiles = profiles; _appointments = appointments; _prescriptions = prescriptions;
            _labOrders = labOrders; _vitals = vitals; _audit = audit; _hub = hub;
        }

        private int PatientId => _profiles.GetPatientIdByUserId(CurrentUserId)
            ?? throw new InvalidOperationException("Patient profile not found for this user.");

        [HttpGet("appointments")]
        public IActionResult GetAppointments() => Ok(_appointments.GetForPatient(PatientId));

        [HttpPost("appointments")]
        public async Task<IActionResult> BookAppointment(CreateAppointmentRequest request)
        {
            var id = _appointments.Create(PatientId, request.DoctorId, request.AppointmentDate, request.Reason);
            _audit.Log(CurrentUserId, "BookAppointment", "Appointment", id.ToString(), null, HttpContext.Connection.RemoteIpAddress?.ToString());
            await _hub.Clients.Group($"Doctor-{request.DoctorId}").SendAsync("NewAppointment", new { id, request.AppointmentDate });
            return CreatedAtAction(nameof(GetAppointments), new { id }, new { id });
        }

        [HttpGet("prescriptions")]
        public IActionResult GetPrescriptions() => Ok(_prescriptions.GetForPatient(PatientId));

        [HttpGet("lab-orders")]
        public IActionResult GetLabOrders() => Ok(_labOrders.GetForPatient(PatientId));

        [HttpGet("vitals")]
        public IActionResult GetVitals() => Ok(_vitals.GetForPatient(PatientId));
    }
}
