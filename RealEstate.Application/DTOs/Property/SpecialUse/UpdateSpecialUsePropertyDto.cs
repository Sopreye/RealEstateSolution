using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Property.SpecialUse
{
    public class UpdateSpecialUsePropertyDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public PropertyStatus? Status { get; set; }

        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? MinimumStay { get; set; }
        public string? Amenities { get; set; }
        public SpecialUsePropertyType? UseType { get; set; }
    }

}
