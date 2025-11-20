using RealEstate.Application.DTOs.Property.Common;
using RealEstate.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.DTOs.Property.Commercial
{
    public class CreateCommercialPropertyDto : BaseCreatePropertyDto
    {
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? Capacity { get; set; }
        public int? Floors { get; set; }

        public CommercialPropertyType? CommercialPropertyType { get; set; }
    }

}
