using RealEstate.Application.DTOs.Property.Common;
using RealEstate.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.DTOs.Property.SpecialUse
{
    public class CreateSpecialUsePropertyDto : BaseCreatePropertyDto
    {
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? MinimumStay { get; set; }
        public string? Amenities { get; set; }
        public SpecialUsePropertyType? UseType { get; set; }
    }

}
