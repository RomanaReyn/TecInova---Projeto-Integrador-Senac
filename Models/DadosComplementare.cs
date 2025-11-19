using System;
using System.Collections.Generic;

namespace MeuPrimeiroMvc.Models;

public partial class DadosComplementare
{
    public int Id { get; set; }

    public string? Nome { get; set; }

    public string? Sobrenome { get; set; }

    public int? Matricula { get; set; }

    public int? Cep { get; set; }

    public string? Endereco { get; set; }

    public int? NumeroEndereco { get; set; }

    public string? Complemento { get; set; }

    public DateOnly? DataNascimento { get; set; }

    public string? Senha { get; set; }

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}
