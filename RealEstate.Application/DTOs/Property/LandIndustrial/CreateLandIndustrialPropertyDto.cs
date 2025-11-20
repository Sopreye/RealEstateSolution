using RealEstate.Application.DTOs.Property.Common;
using RealEstate.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.DTOs.Property.LandIndustrial
{
    public class CreateLandIndustrialPropertyDto : BaseCreatePropertyDto
    {
        [Required]
        public ZoningType ZoningType { get; set; }

        [Required]
        public DevelopmentStatus DevelopmentStatus { get; set; }

        public string? Topography { get; set; }
        public string? Accessibility { get; set; }
    }

}
