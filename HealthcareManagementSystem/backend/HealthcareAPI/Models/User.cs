namespace HealthcareAPI.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class Appointment
    {
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Status { get; set; } = "Scheduled";
        public string? Reason { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }
    }

    public class Prescription
    {
        public int PrescriptionId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string MedicationName { get; set; } = string.Empty;
        public string? Dosage { get; set; }
        public string? Instructions { get; set; }
        public string Status { get; set; } = "Pending";
        public int? PharmacyId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? FulfilledAt { get; set; }
        public string? PatientName { get; set; }
        public string? DoctorName { get; set; }
    }

    public class LabOrder
    {
        public int LabOrderId { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public string TestName { get; set; } = string.Empty;
        public string Status { get; set; } = "Ordered";
        public string? ResultText { get; set; }
        public DateTime OrderedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }

    public class Vital
    {
        public int VitalId { get; set; }
        public int PatientId { get; set; }
        public int NurseId { get; set; }
        public int HeartRate { get; set; }
        public string? BloodPressure { get; set; }
        public decimal Temperature { get; set; }
        public int OxygenSaturation { get; set; }
        public DateTime RecordedAt { get; set; }
    }

    public class InventoryItem
    {
        public int InventoryItemId { get; set; }
        public int PharmacyId { get; set; }
        public string MedicationName { get; set; } = string.Empty;
        public int QuantityOnHand { get; set; }
        public int ReorderLevel { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
