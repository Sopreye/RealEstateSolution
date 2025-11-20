using RealEatate.Domain.Entities;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Common
{
    public abstract class BaseProperty : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public PropertyType PropertyType { get; set; }
        public PropertyStatus Status { get; set; }
        public double? LandSizeSqm { get; set; }
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public bool HasRoadAccess { get; set; }
        public bool HasWater { get; set; }
        public bool HasElectricity { get; set; }
        public bool IsApproved { get; set; }
        public Guid OwnerId { get; set; }
        public Guid AgentId { get; set; }

        public ICollection<PropertyMedia> Media { get; set; } = new List<PropertyMedia>();
        public ICollection<PropertyDocument> Documents { get; set; } = new List<PropertyDocument>();
    }
}
