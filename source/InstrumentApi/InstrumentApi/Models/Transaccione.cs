using System;
using System.Collections.Generic;

namespace InstrumentApi.Models;

public partial class Transaccione
{
    public int Id { get; set; }

    public int CuentaId { get; set; }

    public decimal Monto { get; set; }

    public DateTime Fecha { get; set; }

    public virtual Cuenta Cuenta { get; set; } = null!;
}
