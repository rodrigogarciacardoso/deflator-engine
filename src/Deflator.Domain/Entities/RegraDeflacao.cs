namespace Deflator.Domain.Entities
{
    public class RegraDeflacao
    {
        public int Id { get; set; }

        public string SiglaLoja { get; set; }

        public byte ModeloReceita { get; set; }

        public string? CategoriaVeiculo { get; set; }

        public decimal PercentualDeflacao { get; set; }
    }
}
