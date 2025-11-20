using RealEstate.Application.DTOs.Property.Common;
using RealEstate.Domain.Enums;

namespace RealEstate.Application.DTOs.Property.Commercial
{
    public class CommercialPropertyDto : BasePropertyDto
    {
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? Capacity { get; set; }
        public int? Floors { get; set; }

        public CommercialPropertyType? BusinessType { get; set; }
    }

}
