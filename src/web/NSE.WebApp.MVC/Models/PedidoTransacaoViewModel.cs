using NSE.Core.Validation;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace NSE.WebApp.MVC.Models
{
    public class PedidoTransacaoViewModel
    {
        #region Pedido

        public decimal ValorTotal { get; set; }
        public decimal Desconto { get; set; }
        public string VoucherCodigo { get; set; }
        public bool VoucherUtilizado { get; set; }

        public List<ItemCarrinhoViewModel> Itens { get; set; } = new List<ItemCarrinhoViewModel>();

        #endregion

        #region Endereço

        public EnderecoViewModel Endereco { get; set; }

        #endregion

        #region Cartão
        [Required]
        [DisplayName("Número do Cartão")]
        public string NumeroCartao { get; set; }

        [Required]
        [DisplayName("Como escrito no cartão")]
        public string NomeCartao { get; set; }

        [Required]
        [RegularExpression(@"(0[1-9]|1[0-2])\/[0-9]{2}", ErrorMessage = "O vencimento deve estar no padrão MM/AA")]
        [CartaoExpiracao(ErrorMessage = "Cartão Expirado")]
        [DisplayName("Data de Vencimento MM/AA")]
        public string ExpiracaoCartao { get; set; }

        [Required]
        [DisplayName("Código de Segurança")]
        public string CvvCartao { get; set; }

        #endregion
    }
}
