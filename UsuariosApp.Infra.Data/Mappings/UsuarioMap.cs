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
    public class UsuarioMap : IEntityTypeConfiguration<Usuario>
    {
        public void Configure(EntityTypeBuilder<Usuario> builder)
        {
            builder.ToTable("USUARIO"); //nome da tabela

            builder.HasKey(u => u.Id); //chave primária

            builder.Property(u => u.Id) //campo
                .HasColumnName("ID");

            builder.Property(u => u.Nome) //campo
                .HasColumnName("NOME")
                .HasMaxLength(150)
                .IsRequired();

            builder.Property(u => u.Email) //campo
                .HasColumnName("EMAIL")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.Senha) //campo
                .HasColumnName("SENHA")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u => u.PerfilId) //campo
                .HasColumnName("PERFIL_ID")
                .IsRequired();

            builder.HasIndex(u => u.Email) //campo único
                .IsUnique();

            builder.HasOne(u => u.Perfil) //usuário TEM 1 perfil
                .WithMany(p => p.Usuarios) //perfil TEM MUITOS usuários
                .HasForeignKey(u => u.PerfilId); //chave estrangeira
        }
    }
}



