using System.Collections.Generic;

namespace NSE.Compras.BFF.Models
{
    public class CarrinhoDTO
    {
        public decimal ValorTotal { get; set; }
        public VoucherDTO Voucher { get; set; }
        public bool VoucherUtilizado { get; set; }
        public decimal Desconto { get; set; }
        public List<ItemCarrinhoDTO> Items { get; set; } = new List<ItemCarrinhoDTO>();
    }
}
