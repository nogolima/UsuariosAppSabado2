using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UsuariosApp.Domain.Entities;

namespace UsuariosApp.Infra.Data.Mappings
{
    public class PerfilMap: IEntityTypeConfiguration<Perfil>
    {
        public void Configure(EntityTypeBuilder<Perfil> builder)
        {
           builder.ToTable("PERFIL"); //Nome da tabela

              builder.HasKey(p => p.Id); //Chave primária

                builder.Property(p => p.Nome) //Campo
                    .HasColumnName("NOME") 
                    .HasMaxLength(25)
                    .IsRequired(); //Obrigatório

                builder.HasIndex(p => p.Nome)
                    .IsUnique(); // campo único
        }
    }
}
