using AutoMapper;
using PaymentService.API.Models;

namespace PaymentService.API.DTOs
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Paiement, PaiementDTO>();
        }
    }
}