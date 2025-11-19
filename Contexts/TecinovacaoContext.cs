using System;
using System.Collections.Generic;
using MeuPrimeiroMvc.Models;
using Microsoft.EntityFrameworkCore;

namespace MeuPrimeiroMvc.Contexts;

public partial class TecinovacaoContext : DbContext
{
    public TecinovacaoContext()
    {
    }

    public TecinovacaoContext(DbContextOptions<TecinovacaoContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Chamado> Chamados { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<DadosComplementare> DadosComplementares { get; set; }

    public virtual DbSet<Funcionario> Funcionarios { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Techinovacao;Integrated Security=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Chamado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Chamado__3213E83F9569215A");

            entity.ToTable("Chamado");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ClienteId).HasColumnName("Cliente_id");
            entity.Property(e => e.DataAbertura)
                .HasColumnType("datetime")
                .HasColumnName("dataAbertura");
            entity.Property(e => e.FuncionarioId).HasColumnName("Funcionario_id");

            entity.HasOne(d => d.Cliente).WithMany(p => p.Chamados)
                .HasForeignKey(d => d.ClienteId)
                .HasConstraintName("FK__Chamado__Cliente__5441852A");

            entity.HasOne(d => d.Funcionario).WithMany(p => p.Chamados)
                .HasForeignKey(d => d.FuncionarioId)
                .HasConstraintName("FK__Chamado__Funcion__5535A963");
        });

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Cliente__3213E83F934BBB68");

            entity.ToTable("Cliente");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.DadosComplementaresId).HasColumnName("DadosComplementares_id");
            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_id");

            entity.HasOne(d => d.DadosComplementares).WithMany(p => p.Clientes)
                .HasForeignKey(d => d.DadosComplementaresId)
                .HasConstraintName("FK__Cliente__DadosCo__5165187F");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Clientes)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Cliente__Usuario__5070F446");
        });

        modelBuilder.Entity<DadosComplementare>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__DadosCom__3213E83F1F945ED9");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Cep).HasColumnName("cep");
            entity.Property(e => e.Complemento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("complemento");
            entity.Property(e => e.DataNascimento).HasColumnName("dataNascimento");
            entity.Property(e => e.Endereco)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("endereco");
            entity.Property(e => e.Matricula).HasColumnName("matricula");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.NumeroEndereco).HasColumnName("numeroEndereco");
            entity.Property(e => e.Senha)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("senha");
            entity.Property(e => e.Sobrenome)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("sobrenome");
        });

        modelBuilder.Entity<Funcionario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Funciona__3213E83FB9B3203A");

            entity.ToTable("Funcionario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UsuarioId).HasColumnName("Usuario_id");

            entity.HasOne(d => d.Usuario).WithMany(p => p.Funcionarios)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Funcionar__Usuar__4BAC3F29");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuario__3213E83F1EFDA031");

            entity.ToTable("Usuario");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Matricula).HasColumnName("matricula");
            entity.Property(e => e.Nome)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("nome");
            entity.Property(e => e.Senha)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Sobrenome)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("sobrenome");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
