using HealthcareAPI.DTOs;
using HealthcareAPI.Hubs;
using HealthcareAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HealthcareAPI.Controllers
{
    [ApiController]
    [Route("api/doctor")]
    [Authorize(Roles = "Doctor")]
    public class DoctorController : BaseApiController
    {
        private readonly ProfileRepository _profiles;
        private readonly AppointmentRepository _appointments;
        private readonly PrescriptionRepository _prescriptions;
        private readonly LabOrderRepository _labOrders;
        private readonly AuditLogRepository _audit;
        private readonly IHubContext<ClinicalHub> _hub;

        public DoctorController(ProfileRepository profiles, AppointmentRepository appointments, PrescriptionRepository prescriptions,
            LabOrderRepository labOrders, AuditLogRepository audit, IHubContext<ClinicalHub> hub)
        {
            _profiles = profiles; _appointments = appointments; _prescriptions = prescriptions;
            _labOrders = labOrders; _audit = audit; _hub = hub;
        }

        private int DoctorId => _profiles.GetDoctorIdByUserId(CurrentUserId)
            ?? throw new InvalidOperationException("Doctor profile not found for this user.");

        [HttpGet("appointments")]
        public IActionResult GetAppointments() => Ok(_appointments.GetForDoctor(DoctorId));

        [HttpPut("appointments/{id}/status")]
        public IActionResult UpdateAppointmentStatus(int id, [FromBody] string status)
        {
            if (!_appointments.UpdateStatus(id, status)) return NotFound();
            _audit.Log(CurrentUserId, "UpdateAppointmentStatus", "Appointment", id.ToString(), status, HttpContext.Connection.RemoteIpAddress?.ToString());
            return NoContent();
        }

        [HttpGet("prescriptions")]
        public IActionResult GetPrescriptions() => Ok(_prescriptions.GetForDoctor(DoctorId));

        [HttpPost("prescriptions")]
        public async Task<IActionResult> CreatePrescription(CreatePrescriptionRequest request)
        {
            var id = _prescriptions.Create(request.PatientId, DoctorId, request.MedicationName, request.Dosage, request.Instructions);
            _audit.Log(CurrentUserId, "CreatePrescription", "Prescription", id.ToString(), request.MedicationName, HttpContext.Connection.RemoteIpAddress?.ToString());
            await _hub.Clients.Group("Pharmacy").SendAsync("NewPrescription", new { id, request.MedicationName });
            return CreatedAtAction(nameof(GetPrescriptions), new { id }, new { id });
        }

        [HttpGet("lab-orders")]
        public IActionResult GetLabOrders() => Ok(_labOrders.GetForDoctor(DoctorId));

        [HttpPost("lab-orders")]
        public async Task<IActionResult> CreateLabOrder(CreateLabOrderRequest request)
        {
            var id = _labOrders.Create(request.PatientId, DoctorId, request.TestName);
            _audit.Log(CurrentUserId, "CreateLabOrder", "LabOrder", id.ToString(), request.TestName, HttpContext.Connection.RemoteIpAddress?.ToString());
            await _hub.Clients.Group("Lab").SendAsync("NewLabOrder", new { id, request.TestName });
            return CreatedAtAction(nameof(GetLabOrders), new { id }, new { id });
        }
    }
}
