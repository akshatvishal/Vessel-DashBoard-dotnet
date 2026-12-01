namespace vesselcrud2.Models
{
    public class VesselAuditLog
    {
        public int HistoryId { get; set; }

        public int VesselId { get; set; }

        public string ActionType { get; set; }

        public string? OldName { get; set; }
        public string? NewName { get; set; }

        public int? OldCapacity { get; set; }
        public int? NewCapacity { get; set; }

        public string? OldCountry { get; set; }
        public string? NewCountry { get; set; }

        public string? OldMmsiNumber { get; set; }
        public string? NewMmsiNumber { get; set; }

        public DateTime ChangedAt { get; set; }
    }
}