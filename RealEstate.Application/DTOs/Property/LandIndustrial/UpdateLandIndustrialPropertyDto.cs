using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Property.LandIndustrial
{
    public class UpdateLandIndustrialPropertyDto
    {
        public decimal? Price { get; set; }
        public PropertyStatus? Status { get; set; }

        public ZoningType? ZoningType { get; set; }
        public DevelopmentStatus? DevelopmentStatus { get; set; }
        public string? Topography { get; set; }
        public string? Accessibility { get; set; }
    }

}
