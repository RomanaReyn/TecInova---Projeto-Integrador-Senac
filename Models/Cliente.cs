using System;
using System.Collections.Generic;

namespace MeuPrimeiroMvc.Models;

public partial class Cliente
{
    public int Id { get; set; }

    public int? UsuarioId { get; set; }

    public int? DadosComplementaresId { get; set; }

    public virtual ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();

    public virtual DadosComplementare? DadosComplementares { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
