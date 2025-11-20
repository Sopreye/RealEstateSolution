using RealEstate.Application.DTOs.Property.Common;

namespace RealEstate.Application.DTOs.Property.Residetial
{
    public class ResidentialPropertyDto : BasePropertyDto
    {
        public int Bathrooms { get; set; }
        public int Bedrooms { get; set;}
    }
}
