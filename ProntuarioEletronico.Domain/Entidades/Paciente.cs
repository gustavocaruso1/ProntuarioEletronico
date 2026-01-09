using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProntuarioEletronico.Domain.Entidades
{
    public class Paciente : BaseEntity
    {
        public string NomeCompleto { get; set; }
        public DateTime DataNascimento { get; set; }
        public string Endereco { get; set; }
        public string Telefone {  get; set; }
        public string Email { get; set; }   
        public ICollection<SessaoTerapia> SessoesTerapias { get; set; }
        public ICollection<AvaliacaoPsicologica> AvaliacoesPsicologicas { get; set; }

    }
}
