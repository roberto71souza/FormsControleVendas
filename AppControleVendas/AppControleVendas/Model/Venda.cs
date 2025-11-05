using System;

namespace AppControleVendas.Model
{
    public class Venda
    {
        public string Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime DataVenda { get; set; }
        public decimal TotalVenda { get; set; }
        public string Observacoes { get; set; }

    }
}
