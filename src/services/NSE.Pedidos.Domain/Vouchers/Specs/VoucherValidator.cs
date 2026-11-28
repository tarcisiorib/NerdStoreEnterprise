using NetDevPack.Specification;

namespace NSE.Pedidos.Domain.Vouchers.Specs
{
    public class VoucherValidator: SpecValidator<Voucher>
    {
        public VoucherValidator()
        {
            var dataSpec = new VoucherDataSpecification();
            var quantidadeSpec = new VoucherQuantidadeSpecification();
            var ativoSpec = new VoucherAtivoSpecification();

            Add("dataSpec", new Rule<Voucher>(dataSpec, "Este voucher está expirado"));
            Add("quantidadeSpec", new Rule<Voucher>(quantidadeSpec, "Este voucher já foi utilizado"));
            Add("ativoSpec", new Rule<Voucher>(ativoSpec, "Este voucher não está mais ativo"));
        }
    }
}
