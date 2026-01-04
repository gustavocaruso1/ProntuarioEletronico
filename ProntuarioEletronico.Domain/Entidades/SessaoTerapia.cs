using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProntuarioEletronico.Domain.Entidades
{
    public class SessaoTerapia : BaseEntity
    {
        public DateTime DataSessao { get; set; }
        public string Observacoes { get; set; }

        //chave estrangeira do paciente
        public int PacienteId { get; set; } 
        public Paciente Paciente { get; set;  }
    }
}
