using RealEstate.Domain.Common;

namespace RealEstate.Domain.Entities.Property
{
    public class CommercialProperty : BaseProperty
    {
        public int? Bedrooms { get; set; }
        public int? Bathrooms { get; set; }
        public int? Capacity { get; set; }
        public int? Floors { get; set; }
    }

}
