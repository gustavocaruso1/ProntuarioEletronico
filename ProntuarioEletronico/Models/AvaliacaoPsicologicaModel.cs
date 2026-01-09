namespace ProntuarioEletronico.Application.Models
{
    public class AvaliacaoPsicologicaModel
    {
        public int Id { get; set; }
        public DateTime DataAvaliacao { get; set; }
        public string Observacoes { get; set; }
        public int PacienteId { get; set; }
    }
}
