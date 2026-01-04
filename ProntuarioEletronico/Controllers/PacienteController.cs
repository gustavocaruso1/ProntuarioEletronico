using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProntuarioEletronico.Application.Models;
using ProntuarioEletronico.Domain.Entidades;
using ProntuarioEletronico.Domain.Interfaces;
using ProntuarioEletronico.Service.Validators;

namespace ProntuarioEletronico.Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PacienteController : ControllerBase
    {
        private readonly IBaseService<Paciente> _service;

        public PacienteController(IBaseService<Paciente> service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Create(PacienteModel model)
        {
            return Execute(() =>
                _service.Add<PacienteModel, PacienteValidator>(model)
            );
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Execute(() =>
                _service.Get<PacienteModel>()
            );
        }
        private IActionResult Execute(Func<object> func)
        {
            try
            {
                return Ok(func());
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
