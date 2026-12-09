using System;
using System.Collections.Generic;
using System.Linq;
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

    // Se implementan a fondo en la rama feature/algoritmos
    public void QuickSort(List<Videojuego> lista)
    {
        throw new NotImplementedException("Se implementará en la rama feature/algoritmos.");
    }

    public List<Videojuego> MergeSort(List<Videojuego> lista)
    {
        throw new NotImplementedException("Se implementará en la rama feature/algoritmos.");
    }

    public int BusquedaBinaria(string titulo)
    {
        throw new NotImplementedException("Se implementará en la rama feature/algoritmos.");
    }
}