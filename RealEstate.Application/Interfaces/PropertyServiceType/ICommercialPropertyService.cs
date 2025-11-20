using RealEstate.Application.DTOs.Property.Commercial;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealEstate.Application.Interfaces.PropertyServiceType
{
    public interface ICommercialPropertyService : IPropertyService<CommercialPropertyDto, CreateCommercialPropertyDto, UpdateCommercialPropertyDto>
    {
    }
}
