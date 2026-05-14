using System;
using System.Collections.Generic;

namespace RelacionESANBD.Data;

public partial class Productos
{
    public int IdProducto { get; set; }

    public string NombreProducto { get; set; } = null!;

    public int IdCategoria { get; set; }

    public decimal Precio { get; set; }

    public int? Stock { get; set; }

    public virtual Categorias IdCategoriaNavigation { get; set; } = null!;
}
