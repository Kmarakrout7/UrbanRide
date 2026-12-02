using AutoMapper;
using RideService.Domain.Entities;

namespace RideService.Application.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseDTO>();

            CreateMap<CourseInputDTO, Course>()
                .ForMember(
                    d => d.CourseId,
                    o => o.Ignore())
                .ForMember(
                    d => d.ConducteurId,
                    o => o.Ignore())
                .ForMember(
                    d => d.PrixEstime,
                    o => o.Ignore())
                .ForMember(
                    d => d.DateDemande,
                    o => o.Ignore())
                .ForMember(
                    d => d.DateFin,
                    o => o.Ignore())
                .ForMember(
                    d => d.Statut,
                    o => o.Ignore())
                .ForMember(
                    d => d.PaiementEffectue,
                    o => o.Ignore());
        }
    }
}