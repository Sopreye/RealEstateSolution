using RealEstate.Application.DTOs.PropertyDocument;
using RealEstate.Application.DTOs.PropertyMedia;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Property.Common
{
    public abstract class BasePropertyDto
    {
        public Guid Id { get; set; }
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
        public List<PropertyMediaDto> Media { get; set; } = new();
        public List<PropertyDocumentDto> Documents { get; set; } = new();
    }
}
