using RealEstate.Application.DTOs.Property.LandIndustrial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.Interfaces.PropertyServiceType
{
    public interface ILandIndustrialPropertyService : IPropertyService<LandIndustrialPropertyDto, CreateLandIndustrialPropertyDto, UpdateLandIndustrialPropertyDto>
    { }
}
