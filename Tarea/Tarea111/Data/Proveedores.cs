namespace RelacionESANBD.Data
{
    public class Proveedores
    {
        //agregamos estructura a la tabla proveedores.
        public int Id { get; set; }
        public string NombreEmpresa { get; set; } = null!;
        public string? Telefono { get; set; }
        public virtual ICollection<Productos> Productos { get; set; } = new List<Productos>();
    }
}
