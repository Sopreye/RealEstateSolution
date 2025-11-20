using RealEstate.Application.DTOs.Property.Common;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Property.LandIndustrial
{
    public class LandIndustrialPropertyDto : BasePropertyDto
    {
        public ZoningType ZoningType { get; set; }
        public DevelopmentStatus DevelopmentStatus { get; set; }

        public string? Topography { get; set; }
        public string? Accessibility { get; set; }
    }

}
