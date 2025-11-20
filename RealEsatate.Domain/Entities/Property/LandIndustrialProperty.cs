using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities.Property
{
    public class LandIndustrialProperty : BaseProperty
    {
        public string ZoningType { get; set; } = string.Empty;
        public string DevelopmentStatus { get; set; } = string.Empty;
    }

}
