using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProntuarioEletronico.Application.Models;
using ProntuarioEletronico.Domain.Entidades;
using ProntuarioEletronico.Service.Services;

namespace ProntuarioEletronico.Application.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AvaliacaoPsicologicaController : ControllerBase
    {
        private readonly AvaliacaoPsicologicaService _service;

        public AvaliacaoPsicologicaController(AvaliacaoPsicologicaService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Create(AvaliacaoPsicologicaModel model)
        {
            var entity = new AvaliacaoPsicologica
            {
                DataAvaliacao = model.DataAvaliacao,
                Observacoes = model.Observacoes,
                PacienteId = model.PacienteId
            };

            _service.Adicionar(entity);

            return Ok();
        }
    }
}
