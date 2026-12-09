using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Gestores;

public class GestorVideojuegos : IGestorVideojuegos
{
    public List<Videojuego> JuegosDisponibles { get; }

    public GestorVideojuegos()
    {
        JuegosDisponibles = new List<Videojuego>();
    }

    public void AgregarJuego(Videojuego juego)
    {
        ArgumentNullException.ThrowIfNull(juego);

        bool yaExiste = JuegosDisponibles.Any(j =>
            j.Titulo.Equals(juego.Titulo, StringComparison.OrdinalIgnoreCase));

        if (!yaExiste)
        {
            JuegosDisponibles.Add(juego);
        }
    }

    public bool EliminarJuego(Videojuego juego)
    {
        if (juego == null)
        {
            return false;
        }

        return JuegosDisponibles.Remove(juego);
    }

    public bool EliminarPorIndice(int indice)
    {
        if (indice >= 0 && indice < JuegosDisponibles.Count)
        {
            JuegosDisponibles.RemoveAt(indice);
            return true;
        }

        return false;
    }

    public List<Videojuego> BuscarPorTitulo(string texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
        {
            return new List<Videojuego>();
        }

        return JuegosDisponibles
            .Where(j => j.Titulo.Contains(texto, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    public void LimpiarCatalogo()
    {
        JuegosDisponibles.Clear();
    }

    public void QuickSort(List<Videojuego> lista)
    {
        var ordenamiento = new QuickSort();
        ordenamiento.OrdenarQuickSort(lista);
    }

    public List<Videojuego> MergeSort(List<Videojuego> lista)
    {
        var ordenamiento = new MergeSort();
        return ordenamiento.OrdenarMergeSort(lista);
    }

    public int BusquedaBinaria(string titulo)
    {
        return Gestores.BusquedaBinaria.BuscarPorTitulo(JuegosDisponibles, titulo);
    }
}