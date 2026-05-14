namespace RelacionESANBD.Data
{
    public class PrecioHistorial
    {
        //agregamos la estructura de la tabla precio historial.
        public int Id { get; set; }
        public int IdProducto { get; set; }
        public decimal PrecioAnterior { get; set; }
        public DateTime FechaCambio { get; set; }
    }
}
