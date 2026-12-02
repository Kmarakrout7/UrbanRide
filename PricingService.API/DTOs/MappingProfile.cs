using AutoMapper;
using PricingService.API.Models;

namespace PricingService.API.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Mapping Zone

            CreateMap<Zone, ZoneDTO>();

            CreateMap<ZoneInputDTO, Zone>()
                .ForMember(
                    dest => dest.ZoneId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Tarif,
                    opt => opt.Ignore());

            // Mapping Tarif

            CreateMap<Tarif, TarifDTO>();

            CreateMap<TarifInputDTO, Tarif>()
                .ForMember(
                    dest => dest.TarifId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Zone,
                    opt => opt.Ignore());
        }
    }
}