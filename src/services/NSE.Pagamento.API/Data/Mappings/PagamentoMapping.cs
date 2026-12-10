using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NSE.Pagamentos.API.Models;

namespace NSE.Pagamentos.API.Data.Mappings
{
    public class PagamentoMapping : IEntityTypeConfiguration<Pagamento>
    {
        public void Configure(EntityTypeBuilder<Pagamento> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Ignore(p => p.CartaoCredito);

            builder.HasMany(p => p.Transacoes)
                .WithOne(t => t.Pagamento)
                .HasForeignKey(t => t.PagamentoId);

            builder.ToTable("Pagamentos");
        }
    }
}
