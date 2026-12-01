namespace Vessels_crud.Models.Entities
{
    public class Vessel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string IMO { get; set; } = string.Empty;
        public string MMSI { get; set;  } = string.Empty;
        public string flag { get; set; } = string.Empty;
        public string vesselType { get; set; } = string.Empty;
        public VesselStatus status { get; set; }
    }
}

public enum VesselStatus
{

    Active,
    Inactive,

}
