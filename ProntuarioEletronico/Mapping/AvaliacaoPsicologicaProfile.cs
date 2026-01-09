using AutoMapper;
using ProntuarioEletronico.Application.Models;
using ProntuarioEletronico.Domain.Entidades;

namespace ProntuarioEletronico.Application.Mapping
{
    public class AvaliacaoPsicologicaProfile : Profile
    {
        public AvaliacaoPsicologicaProfile()
        {
            CreateMap<AvaliacaoPsicologicaModel, AvaliacaoPsicologica>();
            CreateMap<AvaliacaoPsicologica, AvaliacaoPsicologicaModel>();
        }
    }
}
