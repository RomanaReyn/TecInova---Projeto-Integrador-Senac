using System;
using System.Collections.Generic;

namespace MeuPrimeiroMvc.Models;

public partial class Funcionario
{
    public int Id { get; set; }

    public int? UsuarioId { get; set; }

    public virtual ICollection<Chamado> Chamados { get; set; } = new List<Chamado>();

    public virtual Usuario? Usuario { get; set; }
}
