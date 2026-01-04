using AutoMapper;
using ProntuarioEletronico.Application.Models;
using ProntuarioEletronico.Domain.Entidades;

namespace ProntuarioEletronico.Application.Mapping
{
    public class SessaoTerapiaProfile : Profile
    {
        public SessaoTerapiaProfile()
        {
            CreateMap<SessaoTerapia, SessaoTerapiaModel>();
            CreateMap<SessaoTerapiaModel, SessaoTerapia>();
        }
    }
}
