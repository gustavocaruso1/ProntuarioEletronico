using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProntuarioEletronico.Domain.Entidades
{
    public class AvaliacaoPsicologica : BaseEntity
    {
        public DateTime DataAvaliacao { get; set; }
        public string Observacoes { get; set; }
        public int PacienteId { get; set; }
        public Paciente Paciente { get; set; }
    }
}
