namespace MiProyectoConsola.Core
{
    public class Articulo
    {
        public required string Nombre { get; set; }
        public required string Sku { get; set; }
        public required string Color { get; set; }
        public required string Marca { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
    }
}