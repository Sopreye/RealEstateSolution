using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Property.Commercial
{
    public class UpdateCommercialPropertyDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public PropertyStatus? Status { get; set; }

        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? Capacity { get; set; }
        public int? Floors { get; set; }

        public CommercialPropertyType? BusinessType { get; set; }
    }

}
