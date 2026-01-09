using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ProntuarioEletronico.Domain.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProntuarioEletronico.Infrastructure.Data.Mapping
{
    public class SessaoTerapiaMap : IEntityTypeConfiguration<SessaoTerapia>
    {
        public void Configure(EntityTypeBuilder<SessaoTerapia> builder)
        {
            builder.ToTable("SessoesTerapias");

            builder.HasKey(s => s.Id);

            builder.Property(s => s.DataSessao)
                .HasColumnType("datetime");

            builder.Property(s => s.Observacoes)
               .HasMaxLength(500);

            builder.HasOne(s => s.Paciente)
               .WithMany(p => p.SessoesTerapias)
               .HasForeignKey(s => s.PacienteId);

        }
    }
}
