using ProntuarioEletronico.Domain.Entidades;
using ProntuarioEletronico.Domain.Interfaces;

public class SessaoTerapiaService
{
    private readonly IBaseRepository<SessaoTerapia> _repository;
    private readonly IBaseRepository<Paciente> _pacienteRepository;

    public SessaoTerapiaService(
        IBaseRepository<SessaoTerapia> repository,
        IBaseRepository<Paciente> pacienteRepository)
    {
        _repository = repository;
        _pacienteRepository = pacienteRepository;
    }

    public void Adicionar(SessaoTerapia sessao)
    {
        var paciente = _pacienteRepository.Select(sessao.PacienteId);

        if (paciente == null)
            throw new Exception("Paciente não encontrado.");

        _repository.Insert(sessao);
    }
}
