using System;
using System.Collections.Generic;
using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;

namespace Juegoteca.Consola
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Inicialización
            var gestor = new GestorVideojuegos();
            var exportador = new ExportadorTxt();
            var servicio = new ServicioVideojuegos(gestor, exportador);

            gestor.AgregarJuego(new Videojuego("Celeste", "Maddy Makes Games", 8));
            gestor.AgregarJuego(new Videojuego("Hollow Knight", "Team Cherry", 40));
            gestor.AgregarJuego(new Videojuego("Minecraft", "Mojang Studios", 100));
            gestor.AgregarJuego(new Videojuego("Tetris", "Alexey Pajitnov", 5));
            gestor.AgregarJuego(new Videojuego("Portal 2", "Valve", 10));
            gestor.AgregarJuego(new Videojuego("Stardew Valley", "ConcernedApe", 60));
            gestor.AgregarJuego(new Videojuego("Hades", "Supergiant", 25));
            gestor.AgregarJuego(new Videojuego("Zelda: BOTW", "Nintendo", 120));

            Console.WriteLine("Bienvenido al Sistema de Gestión de Videojuegos");

            // 2. Registro de usuario
            Console.WriteLine("\nREGISTRO DE USUARIO");
            Console.Write("Ingrese su nombre de usuario: ");
            string? nombreUsuario = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(nombreUsuario))
            {
                nombreUsuario = "Invitado";
            }

            Usuario usuarioActual = servicio.RegistrarUsuario(nombreUsuario.Trim());
            Console.WriteLine($"Usuario '{usuarioActual.Nombre}' registrado. ¡Bienvenido/a, {usuarioActual.Nombre}!");

            // 3. Creación de colección inicial
            string coleccionActual = "";
            while (string.IsNullOrWhiteSpace(coleccionActual))
            {
                Console.Write("Nombre de su primera colección: ");
                string? entradaColeccion = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(entradaColeccion))
                {
                    Console.WriteLine("El nombre de la colección no puede estar vacío.");
                    continue;
                }

                try
                {
                    usuarioActual.CrearColeccion(entradaColeccion.Trim());
                    coleccionActual = entradaColeccion.Trim();
                    Console.WriteLine($"Colección '{coleccionActual}' creada exitosamente.");
                }
                catch (InvalidOperationException ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }

            // 4. Menú principal (bucle hasta salir)
            bool salir = false;
            while (!salir)
            {
                var juegosCol = usuarioActual.ObtenerColeccion(coleccionActual);
                Console.WriteLine("\nMENÚ PRINCIPAL");
                Console.WriteLine($"Colección actual: '{coleccionActual}' ({juegosCol.Count} juegos)");
                Console.WriteLine("1. Mostrar juegos disponibles");
                Console.WriteLine("2. Ordenar colección (QuickSort o MergeSort)");
                Console.WriteLine("3. Búsqueda binaria en catálogo");
                Console.WriteLine("4. Crear nueva colección");
                Console.WriteLine("5. Cambiar de colección actual");
                Console.WriteLine("6. Ver mis colecciones");
                Console.WriteLine("7. Exportar mis colecciones a .txt");
                Console.WriteLine("8. Salir");
                Console.Write("Seleccione una opción: ");

                string? input = Console.ReadLine();
                if (!int.TryParse(input, out int opcion))
                {
                    Console.WriteLine("Entrada inválida. Ingrese un número del 1 al 8.");
                    continue;
                }

                switch (opcion)
                {
                    case 1:
                        Console.WriteLine("\n--- CATÁLOGO DE JUEGOS DISPONIBLES ---");
                        if (gestor.JuegosDisponibles.Count == 0)
                        {
                            Console.WriteLine("No hay juegos en el catálogo.");
                        }
                        else
                        {
                            for (int i = 0; i < gestor.JuegosDisponibles.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}. {gestor.JuegosDisponibles[i]}");
                            }

                            Console.Write("\n¿Desea agregar algún juego a su colección actual? (s/n): ");
                            string? resp = Console.ReadLine();
                            if (resp?.Trim().Equals("s", StringComparison.OrdinalIgnoreCase) == true)
                            {
                                Console.Write("Ingrese el número del juego a agregar (0 para cancelar): ");
                                if (!int.TryParse(Console.ReadLine(), out int idxJuego))
                                {
                                    Console.WriteLine("Entrada inválida.");
                                }
                                else if (idxJuego == 0)
                                {
                                    Console.WriteLine("Operación cancelada.");
                                }
                                else if (idxJuego > 0 && idxJuego <= gestor.JuegosDisponibles.Count)
                                {
                                    var juegoSeleccionado = gestor.JuegosDisponibles[idxJuego - 1];
                                    try
                                    {
                                        usuarioActual.AgregarJuegoAColeccion(coleccionActual, juegoSeleccionado);
                                        Console.WriteLine($"¡Juego '{juegoSeleccionado.Titulo}' agregado a '{coleccionActual}'!");
                                    }
                                    catch (Exception ex)
                                    {
                                        Console.WriteLine($"Error: {ex.Message}");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Número de juego no válido.");
                                }
                            }
                        }
                        break;

                    case 2:
                        Console.WriteLine("Elija el algoritmo de ordenamiento:");
                        Console.WriteLine("1. QuickSort");
                        Console.WriteLine("2. MergeSort");
                        Console.Write("Seleccione una opción (1/2 o quick/merge): ");
                        string? algOpt = Console.ReadLine()?.Trim().ToLowerInvariant();

                        string algoritmo;
                        if (algOpt == "1" || algOpt == "quick")
                        {
                            algoritmo = "quick";
                        }
                        else if (algOpt == "2" || algOpt == "merge")
                        {
                            algoritmo = "merge";
                        }
                        else
                        {
                            algoritmo = algOpt ?? string.Empty;
                        }

                        try
                        {
                            if (algoritmo != "quick" && algoritmo != "merge")
                            {
                                servicio.OrdenarCatalogo(algoritmo);
                            }

                            var listaColeccion = usuarioActual.ObtenerColeccion(coleccionActual);
                            if (algoritmo == "quick")
                            {
                                gestor.QuickSort(listaColeccion);
                            }
                            else
                            {
                                var ordenada = gestor.MergeSort(listaColeccion);
                                listaColeccion.Clear();
                                listaColeccion.AddRange(ordenada);
                            }

                            int totalHoras = servicio.OrdenarColeccionYCalcularHoras(usuarioActual, coleccionActual);
                            Console.WriteLine($"Colección '{coleccionActual}' ordenada con {algoritmo.ToUpperInvariant()}.");
                            Console.WriteLine($"Total de horas de juego en '{coleccionActual}': {totalHoras} h");
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        catch (KeyNotFoundException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case 3:
                        Console.Write("Ingrese el título del videojuego a buscar: ");
                        string? tituloBusqueda = Console.ReadLine()?.Trim();

                        if (string.IsNullOrWhiteSpace(tituloBusqueda))
                        {
                            Console.WriteLine("Debe ingresar un título para buscar.");
                            break;
                        }

                        int indiceEncontrado = gestor.BusquedaBinaria(tituloBusqueda);
                        if (indiceEncontrado >= 0 && indiceEncontrado < gestor.JuegosDisponibles.Count)
                        {
                            var juegoEncontrado = gestor.JuegosDisponibles[indiceEncontrado];
                            Console.WriteLine($"¡Encontrado! 1. {juegoEncontrado}");
                            Console.Write("Ingrese 1 para agregar a la colección actual o 0 para cancelar: ");
                            if (!int.TryParse(Console.ReadLine(), out int accion))
                            {
                                Console.WriteLine("Entrada inválida. Operación cancelada.");
                            }
                            else if (accion == 1)
                            {
                                try
                                {
                                    usuarioActual.AgregarJuegoAColeccion(coleccionActual, juegoEncontrado);
                                    Console.WriteLine($"Juego '{juegoEncontrado.Titulo}' agregado a '{coleccionActual}'.");
                                }
                                catch (Exception ex)
                                {
                                    Console.WriteLine($"Error: {ex.Message}");
                                }
                            }
                            else if (accion != 0)
                            {
                                Console.WriteLine("Opción no válida. Operación cancelada.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No se encontraron coincidencias con ese título en el catálogo.");
                        }
                        break;

                    case 4:
                        Console.Write("Ingrese el nombre de la nueva colección: ");
                        string? nuevaCol = Console.ReadLine()?.Trim();
                        if (string.IsNullOrWhiteSpace(nuevaCol))
                        {
                            Console.WriteLine("El nombre de la colección no puede estar vacío.");
                            break;
                        }

                        try
                        {
                            usuarioActual.CrearColeccion(nuevaCol);
                            Console.WriteLine($"Colección '{nuevaCol}' creada exitosamente.");
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;

                    case 5:
                        if (usuarioActual.Colecciones.Count == 0)
                        {
                            Console.WriteLine("No tienes colecciones creadas.");
                            break;
                        }

                        Console.WriteLine("Colecciones disponibles:");
                        foreach (var colName in usuarioActual.Colecciones.Keys)
                        {
                            Console.WriteLine($"- {colName}");
                        }

                        Console.Write("Ingrese el nombre de la colección que será la actual: ");
                        string? cambiarA = Console.ReadLine()?.Trim();
                        if (!string.IsNullOrEmpty(cambiarA) && usuarioActual.Colecciones.ContainsKey(cambiarA))
                        {
                            coleccionActual = cambiarA;
                            Console.WriteLine($"Colección actual cambiada a: '{coleccionActual}'");
                        }
                        else
                        {
                            Console.WriteLine("La colección especificada no existe.");
                        }
                        break;

                    case 6:
                        Console.WriteLine("\n--- MIS COLECCIONES ---");
                        usuarioActual.MostrarColecciones();
                        break;

                    case 7:
                        Console.Write("Ingrese la ruta del archivo .txt (ej. colecciones.txt): ");
                        string? ruta = Console.ReadLine()?.Trim();
                        if (string.IsNullOrWhiteSpace(ruta))
                        {
                            ruta = "colecciones.txt";
                        }

                        try
                        {
                            servicio.ExportarColecciones(usuarioActual, ruta);
                            Console.WriteLine($"Colecciones exportadas exitosamente a '{ruta}'.");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error al exportar: {ex.Message}");
                        }
                        break;

                    case 8:
                        salir = true;
                        Console.WriteLine("¡Gracias por usar el Sistema de Gestión de Videojuegos!");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Ingrese un número del 1 al 8.");
                        break;
                }
            }
        }
    }
}

