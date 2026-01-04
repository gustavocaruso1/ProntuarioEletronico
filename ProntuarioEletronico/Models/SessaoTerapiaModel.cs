namespace ProntuarioEletronico.Application.Models
{
    public class SessaoTerapiaModel
    {
        public int Id {  get; set; }
        public DateTime DataSessao { get; set; }
        public string Observacoes { get; set; }

        //chave estrangeira do paciente
        public int PacienteId { get; set; }
    }
}
