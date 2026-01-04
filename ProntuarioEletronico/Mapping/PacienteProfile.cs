using AutoMapper;
using ProntuarioEletronico.Application.Models;
using ProntuarioEletronico.Domain.Entidades;

namespace ProntuarioEletronico.Application.Mapping
{
    public class PacienteProfile : Profile
    {
        public PacienteProfile()
        {
            CreateMap<PacienteModel, Paciente>();
            CreateMap<Paciente, PacienteModel>();
        }
    }
}
