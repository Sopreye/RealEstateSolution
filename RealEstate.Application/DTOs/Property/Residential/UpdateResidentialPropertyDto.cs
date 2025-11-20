using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Property.Residetial
{
    public class UpdateResidentialPropertyDto
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public PropertyStatus? Status { get; set; }

        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
    }

}
