using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ProntuarioEletronico.Application.Models;
using ProntuarioEletronico.Domain.Entidades;

namespace ProntuarioEletronico.Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SessaoTerapiaController : ControllerBase
    {
        private readonly SessaoTerapiaService _service;
        private readonly IMapper _mapper;

        public SessaoTerapiaController(
            SessaoTerapiaService service,
            IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpPost]
        public IActionResult Create(SessaoTerapiaModel model)
        {
            try
            {
                var entity = _mapper.Map<SessaoTerapia>(model);

                _service.Adicionar(entity);

                var response = _mapper.Map<SessaoTerapiaModel>(entity);

                return CreatedAtAction(nameof(Create), response);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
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
