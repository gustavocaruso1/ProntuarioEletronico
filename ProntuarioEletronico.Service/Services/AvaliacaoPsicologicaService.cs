using ProntuarioEletronico.Domain.Entidades;
using ProntuarioEletronico.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProntuarioEletronico.Service.Services
{
    public class AvaliacaoPsicologicaService
    {
        private readonly IBaseRepository<AvaliacaoPsicologica> _repository;
        private readonly IBaseRepository<Paciente> _pacienteRepository;

        public AvaliacaoPsicologicaService(
            IBaseRepository<AvaliacaoPsicologica> repository,
            IBaseRepository<Paciente> pacienteRepository)
        {
            _repository = repository;
            _pacienteRepository = pacienteRepository;
        }

        public void Adicionar(AvaliacaoPsicologica avaliacao)
        {
            var paciente = _pacienteRepository.Select(avaliacao.PacienteId);

            if (paciente == null)
                throw new Exception("Paciente não encontrado.");

            _repository.Insert(avaliacao);
        }
    }
}
