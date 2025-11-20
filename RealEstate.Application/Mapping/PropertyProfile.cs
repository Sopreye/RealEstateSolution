using AutoMapper;
using RealEatate.Domain.Entities;
using RealEstate.Application.DTOs.Property.Commercial;
using RealEstate.Application.DTOs.Property.Common;
using RealEstate.Application.DTOs.Property.LandIndustrial;
using RealEstate.Application.DTOs.Property.Residetial;
using RealEstate.Application.DTOs.Property.SpecialUse;
using RealEstate.Application.DTOs.PropertyDocument;
using RealEstate.Application.DTOs.PropertyMedia;
using RealEstate.Domain.Common;
using RealEstate.Domain.Entities;
using RealEstate.Domain.Entities.Property;


namespace RealEstate.Application.Mapping
{
    public class PropertyProfile : Profile
    {
        public PropertyProfile()
        {
            
            CreateMap<BaseProperty, BasePropertyDto>().ReverseMap();

            CreateMap<ResidentialProperty, ResidentialPropertyDto>().ReverseMap();
            CreateMap<CreateResidentialPropertyDto, ResidentialProperty>().ReverseMap();
            CreateMap<UpdateResidentialPropertyDto, ResidentialProperty>().ReverseMap();

            CreateMap<CommercialProperty, CommercialPropertyDto>().ReverseMap();
            CreateMap<CreateCommercialPropertyDto, CommercialProperty>().ReverseMap();
            CreateMap<UpdateCommercialPropertyDto, CommercialProperty>().ReverseMap();

            CreateMap<LandIndustrialProperty, LandIndustrialPropertyDto>().ReverseMap();
            CreateMap<CreateLandIndustrialPropertyDto, LandIndustrialProperty>().ReverseMap();
            CreateMap<UpdateLandIndustrialPropertyDto, LandIndustrialProperty>().ReverseMap();

            CreateMap<SpecialUseProperty, SpecialUsePropertyDto>().ReverseMap();
            CreateMap<CreateSpecialUsePropertyDto, SpecialUseProperty>().ReverseMap();
            CreateMap<UpdateSpecialUsePropertyDto, SpecialUseProperty>().ReverseMap();

            
            CreateMap<PropertyMedia, PropertyMediaDto>().ReverseMap();
            CreateMap<CreatePropertyMediaDto, PropertyMedia>();
            CreateMap<UpdatePropertyMediaDto, PropertyMedia>();

            
            CreateMap<PropertyDocument, PropertyDocumentDto>().ReverseMap();
            CreateMap<CreatePropertyDocumentDto, PropertyDocument>();
            CreateMap<UpdatePropertyDocumentDto, PropertyDocument>();
        }
    }
}
