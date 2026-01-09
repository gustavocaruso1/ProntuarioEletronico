using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ProntuarioEletronico.Domain.Entidades;
using ProntuarioEletronico.Infrastructure.Data.Mapping;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ProntuarioEletronico.Infrastructure.Data.Context
{
    public class SqlServerContext : DbContext
    {
        public SqlServerContext(DbContextOptions<SqlServerContext> options) : base(options)
        {
            //this.Database.EnsureCreated();
        }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<SessaoTerapia> SessaoesTerapias { get; set; }
        public DbSet<AvaliacaoPsicologica> AvaliacoesPsicologicas { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            var stringConexao = @"Server=NOTEBOOKDELLG3;DataBase=ProntuarioEletronicoDb;Trusted_Connection=True;TrustServerCertificate=True";

            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(stringConexao);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Paciente>(new PacienteMap().Configure);
            modelBuilder.Entity<SessaoTerapia>(new SessaoTerapiaMap().Configure);
            modelBuilder.Entity<AvaliacaoPsicologica>(new AvaliacaoPsicologicaMap().Configure);

        }

    }
}
