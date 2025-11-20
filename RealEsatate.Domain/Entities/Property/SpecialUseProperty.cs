using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities.Property
{
    public class SpecialUseProperty : BaseProperty
    {
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? MinimumStay { get; set; }
        public string? Amenities { get; set; }
    }
}
