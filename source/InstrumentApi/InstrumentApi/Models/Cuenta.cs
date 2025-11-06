using System;
using System.Collections.Generic;

namespace InstrumentApi.Models;

public partial class Cuenta
{
    public int Id { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Saldo { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<Transaccione> Transacciones { get; set; } = new List<Transaccione>();
}
