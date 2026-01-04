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
    public class PacienteMap : IEntityTypeConfiguration<Paciente>
    {
        public void Configure(EntityTypeBuilder<Paciente> builder)
        {
            builder.ToTable("Pacientes");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.NomeCompleto)
                .HasColumnType("varchar(200)");

            builder.Property(p => p.DataNascimento)
                .HasColumnType("datetime");

            builder.Property(p => p.Endereco)
                .HasColumnType("varchar(200)");

            builder.Property(p => p.Telefone)
                .HasColumnType("varchar(20)");

            builder.Property(p => p.Email)
                .HasColumnType("varchar(150)");
        }
    }
}
