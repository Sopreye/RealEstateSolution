using RealEstate.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.DTOs.Property.Common
{
    public abstract class BaseCreatePropertyDto
    {
        [Required]
        public string Title { get; set; } = null!;

        [Required]
        public string Description { get; set; } = null!;

        [Required]
        public decimal Price { get; set; }

        [Required]
        public PropertyType PropertyType { get; set; }

        [Required]
        public PropertyStatus Status { get; set; }

        public double? LandSizeSqm { get; set; }
        public string City { get; set; } = null!;
        public string State { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public bool HasRoadAccess { get; set; }
        public bool HasWater { get; set; }
        public bool HasElectricity { get; set; }

        
        //public string OwnerId { get; set; } = null!;
    }
}
