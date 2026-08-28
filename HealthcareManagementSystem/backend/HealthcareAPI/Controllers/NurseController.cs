using HealthcareAPI.DTOs;
using HealthcareAPI.Hubs;
using HealthcareAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HealthcareAPI.Controllers
{
    [ApiController]
    [Route("api/nurse")]
    [Authorize(Roles = "Nurse")]
    public class NurseController : BaseApiController
    {
        private readonly ProfileRepository _profiles;
        private readonly VitalRepository _vitals;
        private readonly LabOrderRepository _labOrders;
        private readonly AuditLogRepository _audit;
        private readonly IHubContext<ClinicalHub> _hub;

        public NurseController(ProfileRepository profiles, VitalRepository vitals, LabOrderRepository labOrders,
            AuditLogRepository audit, IHubContext<ClinicalHub> hub)
        {
            _profiles = profiles; _vitals = vitals; _labOrders = labOrders; _audit = audit; _hub = hub;
        }

        private int NurseId => _profiles.GetNurseIdByUserId(CurrentUserId)
            ?? throw new InvalidOperationException("Nurse profile not found for this user.");

        [HttpPost("vitals")]
        public async Task<IActionResult> RecordVitals(RecordVitalRequest request)
        {
            var id = _vitals.Record(request.PatientId, NurseId, request.HeartRate, request.BloodPressure, request.Temperature, request.OxygenSaturation);
            _audit.Log(CurrentUserId, "RecordVitals", "Vital", id.ToString(), $"HR={request.HeartRate}", HttpContext.Connection.RemoteIpAddress?.ToString());

            if (request.HeartRate > 120 || request.HeartRate < 50 || request.OxygenSaturation < 92)
            {
                await _hub.Clients.Group("Doctor-Alerts").SendAsync("VitalAlert", new { request.PatientId, request.HeartRate, request.OxygenSaturation });
            }

            return CreatedAtAction(nameof(GetVitals), new { patientId = request.PatientId }, new { id });
        }

        [HttpGet("vitals/{patientId}")]
        public IActionResult GetVitals(int patientId) => Ok(_vitals.GetForPatient(patientId));

        [HttpPut("lab-orders/{id}/result")]
        public IActionResult SubmitLabResult(int id, SubmitLabResultRequest request)
        {
            if (!_labOrders.SubmitResult(id, request.ResultText)) return NotFound();
            _audit.Log(CurrentUserId, "SubmitLabResult", "LabOrder", id.ToString(), null, HttpContext.Connection.RemoteIpAddress?.ToString());
            return NoContent();
        }
    }
}
