using AutoMapper;
using DriverService.API.Models;

namespace DriverService.API.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Conducteur

            CreateMap<Conducteur, ConducteurDTO>();

            CreateMap<ConducteurInputDTO, Conducteur>()
                .ForMember(
                    dest => dest.ConducteurId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Disponible,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Vehicules,
                    opt => opt.Ignore());

            // Vehicule

            CreateMap<Vehicule, VehiculeDTO>();

            CreateMap<VehiculeInputDTO, Vehicule>()
                .ForMember(
                    dest => dest.VehiculeId,
                    opt => opt.Ignore())
                .ForMember(
                    dest => dest.Conducteur,
                    opt => opt.Ignore());
        }
    }
}