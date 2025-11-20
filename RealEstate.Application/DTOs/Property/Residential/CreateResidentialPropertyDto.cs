using RealEstate.Application.DTOs.Property.Common;
using System.ComponentModel.DataAnnotations;

namespace RealEstate.Application.DTOs.Property.Residetial
{
    public class CreateResidentialPropertyDto : BaseCreatePropertyDto
    {
        [Required]
        public int Bedrooms { get; set; }

        [Required]
        public int Bathrooms { get; set; }
    }

}
