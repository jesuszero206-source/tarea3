using System;
using System.Collections.Generic; // Necesario para List<T>
using MiProyectoConsola.Core; // Importar el namespace de Articulo

namespace MiProyectoConsola.Application
{
    class Program
    {
        static List<Articulo> articulos = new List<Articulo>(); // Lista para almacenar los artículos

        static void Main(string[] args)
        {
            articulos.Add(new Articulo
            {
                Nombre = "Laptop",
                Sku = "LAP-001",
                Color = "Plateado",
                Marca = "TechBrand",
                Precio = 1200.50m,
                Stock = 100
            });
            articulos.Add(new Articulo
            {
                Nombre = "Mouse Inalámbrico",
                Sku = "MOU-002",
                Color = "Negro",
                Marca = "ErgoGear",
                Precio = 25.00m,
                Stock = 5
            });
            articulos.Add(new Articulo
            {
                Nombre = "Teclado Mecánico",
                Sku = "TEC-003",
                Color = "RGB",
                Marca = "KeyMaster",
                Precio = 80.00m,
                Stock = 15
            });
            articulos.Add(new Articulo
            {
                Nombre = "Monitor 27 pulgadas",
                Sku = "MON-004",
                Color = "Negro",
                Marca = "ViewSonic",
                Precio = 300.00m,
                Stock = 8
            });

            bool salir = false;
            while (!salir)
            {
                DisplayMenu();
                string opcion = Console.ReadLine() ?? string.Empty;

                switch (opcion)
                {
                    case "1":
                        ConsultarTotalArticulos();
                        break;
                    case "2":
                        ConsultarArticulosBajoStock(10);
                        break;
                    case "3":
                        AgregarNuevoArticulo();
                        break;
                    case "4":
                        MostrarTodosLosArticulos();
                        break;
                    case "5":
                        salir = true;
                        Console.WriteLine("Saliendo de la aplicación...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Por favor, intente de nuevo.");
                        break;
                }
                Console.WriteLine("\nPresione cualquier tecla para continuar...");
                Console.ReadKey();
            }
        }

        static void DisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("--- Menú Principal ---");
            Console.WriteLine("1. Consultar total de artículos");
            Console.WriteLine("2. Consultar artículos con existencias menores a 10");
            Console.WriteLine("3. Agregar un nuevo artículo");
            Console.WriteLine("4. Mostrar todos los artículos");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
        }

        static void ConsultarTotalArticulos()
        {
            Console.WriteLine("\n--- Total de Artículos ---");
            Console.WriteLine($"Hay {articulos.Count} artículos en la lista.");
        }

        static void ConsultarArticulosBajoStock(int umbral)
        {
            Console.WriteLine($"\n--- Artículos con Stock menor a {umbral} ---");
            var articulosBajoStock = articulos.FindAll(a => a.Stock < umbral);

            if (articulosBajoStock.Count == 0)
            {
                Console.WriteLine("No hay artículos con stock bajo el umbral especificado.");
            }
            else
            {
                foreach (var articulo in articulosBajoStock)
                {
                    Console.WriteLine($"  - Nombre: {articulo.Nombre}, Sku: {articulo.Sku}, Stock: {articulo.Stock}");
                }
            }
        }

        static void AgregarNuevoArticulo()
        {
            Console.WriteLine("\n--- Agregar Nuevo Artículo ---");

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine() ?? string.Empty;

            Console.Write("SKU: ");
            string sku = Console.ReadLine() ?? string.Empty;

            Console.Write("Color: ");
            string color = Console.ReadLine() ?? string.Empty;

            Console.Write("Marca: ");
            string marca = Console.ReadLine() ?? string.Empty;

            Console.Write("Precio: ");
            decimal precio;
            while (!decimal.TryParse(Console.ReadLine(), out precio))
            {
                Console.WriteLine("Entrada no válida. Por favor, ingrese un número para el precio:");
                Console.Write("Precio: ");
            }

            Console.Write("Stock: ");
            int stock;
            while (!int.TryParse(Console.ReadLine(), out stock))
            {
                Console.WriteLine("Entrada no válida. Por favor, ingrese un número entero para el stock:");
                Console.Write("Stock: ");
            }

            Articulo nuevoArticulo = new Articulo
            {
                Nombre = nombre,
                Sku = sku,
                Color = color,
                Marca = marca,
                Precio = precio,
                Stock = stock
            };

            articulos.Add(nuevoArticulo);
            Console.WriteLine($"Artículo '{nuevoArticulo.Nombre}' agregado exitosamente.");
        }

        static void MostrarTodosLosArticulos()
        {
            Console.WriteLine("\n--- Todos los Artículos ---");
            if (articulos.Count == 0)
            {
                Console.WriteLine("No hay artículos para mostrar.");
                return;
            }

            foreach (var articulo in articulos)
            {
                Console.WriteLine("--------------------");
                Console.WriteLine($"Nombre: {articulo.Nombre}");
                Console.WriteLine($"SKU: {articulo.Sku}");
                Console.WriteLine($"Color: {articulo.Color}");
                Console.WriteLine($"Marca: {articulo.Marca}");
                Console.WriteLine($"Precio: {articulo.Precio:C}");
                Console.WriteLine($"Stock: {articulo.Stock}");
            }
            Console.WriteLine("--------------------");
        }
    }
}

