using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;
using Xunit;

namespace Juegoteca.Tests;

public class AlgoritmosTests
{
    private readonly GestorVideojuegos _gestor;

    public AlgoritmosTests()
    {
        _gestor = DatosPrueba.GestorPoblado();
    }

    [Fact]
    public void QuickSort_ListaPoblada_OrdenaEnElLugarDeMenorAMayorHoras()
    {
        // Arrange
        var lista = _gestor.JuegosDisponibles;

        // Act
        _gestor.QuickSort(lista);

        // Assert
        Assert.Equal("Tetris", lista[0].Titulo);
        Assert.Equal("Zelda: BOTW", lista[^1].Titulo);
        for (int i = 1; i < lista.Count; i++)
        {
            Assert.True(lista[i - 1].HorasJuego <= lista[i].HorasJuego);
        }
    }

    [Fact]
    public void MergeSort_ListaPoblada_RetornaNuevaListaOrdenadaYConservaOriginal()
    {
        // Arrange
        var original = _gestor.JuegosDisponibles;
        var ordenInicial = original.Select(j => j.Titulo).ToList();

        // Act
        var ordenada = _gestor.MergeSort(original);

        // Assert
        Assert.NotSame(original, ordenada);
        Assert.Equal(ordenInicial, original.Select(j => j.Titulo).ToList());
        Assert.Equal("Tetris", ordenada[0].Titulo);
        Assert.Equal("Zelda: BOTW", ordenada[^1].Titulo);
    }

    [Fact]
    public void QuickSortYMergeSort_CasosLimite_NoLanzanExcepcionYOrdenanCorrectamente()
    {
        // Arrange
        var vacia = new List<Videojuego>();
        var unoSolo = new List<Videojuego> { new Videojuego("Celeste", "Studio", 8) };
        var repetidas = new List<Videojuego>
        {
            new Videojuego("JuegoA", "Estudio", 15),
            new Videojuego("JuegoB", "Estudio", 15),
            new Videojuego("JuegoC", "Estudio", 5)
        };

        // Act
        _gestor.QuickSort(vacia);
        _gestor.QuickSort(unoSolo);
        _gestor.QuickSort(repetidas);
        var mergeRepetidas = _gestor.MergeSort(repetidas);

        // Assert
        Assert.Empty(vacia);
        Assert.Single(unoSolo);
        Assert.Equal(5, repetidas[0].HorasJuego);
        Assert.Equal(15, mergeRepetidas[^1].HorasJuego);
    }

    [Fact]
    public void BusquedaBinaria_TitulosExistentesSinMayusculas_RetornaIndiceValido()
    {
        // Act
        var indiceHades = _gestor.BusquedaBinaria("Hades");
        var indicePortal = _gestor.BusquedaBinaria("PORTAL 2");

        // Assert
        Assert.True(indiceHades >= 0);
        Assert.True(indicePortal >= 0);
    }

    [Fact]
    public void BusquedaBinaria_TituloInexistenteOCatalogoVacio_RetornaMenosUno()
    {
        // Arrange
        var gestorVacio = new GestorVideojuegos();

        // Act & Assert
        Assert.Equal(-1, _gestor.BusquedaBinaria("Juego Que No Existe"));
        Assert.Equal(-1, gestorVacio.BusquedaBinaria("Celeste"));
    }

    [Fact]
    public void BusquedaBinaria_DespuesDeBuscar_ConservaOrdenOriginalDeJuegosDisponibles()
    {
        // Arrange
        var ordenOriginal = _gestor.JuegosDisponibles.Select(j => j.Titulo).ToList();

        // Act
        _ = _gestor.BusquedaBinaria("Hades");

        // Assert
        Assert.Equal(ordenOriginal, _gestor.JuegosDisponibles.Select(j => j.Titulo).ToList());
    }
}