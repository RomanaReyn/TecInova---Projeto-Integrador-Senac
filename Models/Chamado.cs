using System;
using System.Collections.Generic;

namespace MeuPrimeiroMvc.Models;

public partial class Chamado
{
    public int Id { get; set; }

    public int? NumeroChamado { get; set; }

    public DateTime? DataAbertura { get; set; }

    public int? ClienteId { get; set; }

    public int? FuncionarioId { get; set; }

    public virtual Cliente? Cliente { get; set; }

    public virtual Funcionario? Funcionario { get; set; }
}
