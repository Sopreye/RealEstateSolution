using RealEstate.Domain.Common;
using RealEstate.Domain.Enums;

namespace RealEstate.Domain.Entities.Property
{
    public class ResidentialProperty : BaseProperty
    {
        public int Bedrooms { get; set; }
        public int Bathrooms { get; set; }
        //public ResidentialPropertyType PropertyType { get; set; }
    }
}
