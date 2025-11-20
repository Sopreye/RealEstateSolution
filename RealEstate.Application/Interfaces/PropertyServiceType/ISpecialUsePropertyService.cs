using RealEstate.Application.DTOs.Property.SpecialUse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.Interfaces.PropertyServiceType
{
    public interface ISpecialUsePropertyService : IPropertyService<SpecialUsePropertyDto, CreateSpecialUsePropertyDto, UpdateSpecialUsePropertyDto>
    { }
}
