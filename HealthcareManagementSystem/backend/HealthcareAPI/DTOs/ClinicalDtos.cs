namespace HealthcareAPI.DTOs
{
    public class CreateAppointmentRequest
    {
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string? Reason { get; set; }
    }

    public class CreatePrescriptionRequest
    {
        public int PatientId { get; set; }
        public string MedicationName { get; set; } = string.Empty;
        public string? Dosage { get; set; }
        public string? Instructions { get; set; }
    }

    public class CreateLabOrderRequest
    {
        public int PatientId { get; set; }
        public string TestName { get; set; } = string.Empty;
    }

    public class SubmitLabResultRequest
    {
        public string ResultText { get; set; } = string.Empty;
    }

    public class RecordVitalRequest
    {
        public int PatientId { get; set; }
        public int HeartRate { get; set; }
        public string? BloodPressure { get; set; }
        public decimal Temperature { get; set; }
        public int OxygenSaturation { get; set; }
    }

    public class UpdateInventoryRequest
    {
        public string MedicationName { get; set; } = string.Empty;
        public int QuantityOnHand { get; set; }
        public int ReorderLevel { get; set; }
    }
}
