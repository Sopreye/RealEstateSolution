using AutoMapper;
using RealEstate.Application.DTOs.Property.SpecialUse;
using RealEstate.Application.Interfaces.PropertyRepoType;
using RealEstate.Application.Interfaces.PropertyServiceType;
using RealEstate.Application.Services.Common;
using RealEstate.Domain.Entities.Property;

namespace RealEstate.Application.Services.PropertyType
{
    public class SpecialUsePropertyService : BasePropertyService<SpecialUseProperty, SpecialUsePropertyDto, CreateSpecialUsePropertyDto, UpdateSpecialUsePropertyDto>, ISpecialUsePropertyService
    {
        public SpecialUsePropertyService(ISpecialUsePropertyRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }
    }
}
