using AutoMapper;
using RealEstate.Application.DTOs.Property.Residetial;
using RealEstate.Application.Interfaces.PropertyRepoType;
using RealEstate.Application.Interfaces.PropertyServiceType;
using RealEstate.Application.Services.Common;
using RealEstate.Domain.Entities.Property;

namespace RealEstate.Application.Services.PropertyType
{
    public class ResidentialPropertyService: BasePropertyService<ResidentialProperty, ResidentialPropertyDto, CreateResidentialPropertyDto, UpdateResidentialPropertyDto>, IResidentialPropertyService
    {
        public ResidentialPropertyService(IResidentialPropertyRepository repository, IMapper mapper)
            : base(repository, mapper)
        {
        }

        // Add overrides or residential-specific logic if necessary
    }
}
