using HealthcareAPI.DTOs;
using HealthcareAPI.Hubs;
using HealthcareAPI.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace HealthcareAPI.Controllers
{
    [ApiController]
    [Route("api/pharmacy")]
    [Authorize(Roles = "Pharmacy")]
    public class PharmacyController : BaseApiController
    {
        private readonly ProfileRepository _profiles;
        private readonly PrescriptionRepository _prescriptions;
        private readonly InventoryRepository _inventory;
        private readonly AuditLogRepository _audit;
        private readonly IHubContext<ClinicalHub> _hub;

        public PharmacyController(ProfileRepository profiles, PrescriptionRepository prescriptions, InventoryRepository inventory,
            AuditLogRepository audit, IHubContext<ClinicalHub> hub)
        {
            _profiles = profiles; _prescriptions = prescriptions; _inventory = inventory; _audit = audit; _hub = hub;
        }

        private int PharmacyId => _profiles.GetPharmacyIdByUserId(CurrentUserId)
            ?? throw new InvalidOperationException("Pharmacy profile not found for this user.");

        [HttpGet("prescriptions/pending")]
        public IActionResult GetPending() => Ok(_prescriptions.GetPendingForPharmacy());

        [HttpPut("prescriptions/{id}/fulfill")]
        public async Task<IActionResult> Fulfill(int id)
        {
            if (!_prescriptions.Fulfill(id, PharmacyId)) return NotFound();
            _audit.Log(CurrentUserId, "FulfillPrescription", "Prescription", id.ToString(), null, HttpContext.Connection.RemoteIpAddress?.ToString());
            await _hub.Clients.All.SendAsync("PrescriptionFulfilled", new { id });
            return NoContent();
        }

        [HttpGet("inventory")]
        public IActionResult GetInventory() => Ok(_inventory.GetForPharmacy(PharmacyId));

        [HttpPost("inventory")]
        public IActionResult UpsertInventory(UpdateInventoryRequest request)
        {
            _inventory.Upsert(PharmacyId, request.MedicationName, request.QuantityOnHand, request.ReorderLevel);
            _audit.Log(CurrentUserId, "UpdateInventory", "InventoryItem", request.MedicationName, $"Qty={request.QuantityOnHand}", HttpContext.Connection.RemoteIpAddress?.ToString());
            return NoContent();
        }
    }
}
