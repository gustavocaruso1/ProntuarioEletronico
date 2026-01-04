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
    public class AvaliacaoPsicologicaMap : IEntityTypeConfiguration<AvaliacaoPsicologica>
    {
        public void Configure(EntityTypeBuilder<AvaliacaoPsicologica> builder)
        {
            builder.ToTable("AvaliacoesPsicologicas");

            builder.HasKey(a => a.Id);

            builder.Property(a => a.DataAvaliacao)
                .HasColumnType("datetime");

            builder.Property(a => a.Observacoes)
               .HasMaxLength(100);

            builder.HasOne(s => s.Paciente)
               .WithMany(p => p.AvaliacoesPsicologicas)
               .HasForeignKey(s => s.PacienteId);

        }
    }
}
