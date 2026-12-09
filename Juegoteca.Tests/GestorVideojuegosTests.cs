using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Tests.Datos;
using System.Collections.Generic;
using Xunit;

namespace Juegoteca.Tests;

public class GestorVideojuegosTests
{
    private readonly GestorVideojuegos _gestor;

    public GestorVideojuegosTests()
    {
        _gestor = DatosPrueba.GestorPoblado();
    }

    private static GestorVideojuegos CrearGestorPoblado()
    {
        var gestor = new GestorVideojuegos();
        var juegosEjemplo = new List<Videojuego>
        {
            new("Celeste", "Maddy Makes Games", 8),
            new("Hollow Knight", "Team Cherry", 40),
            new("Minecraft", "Mojang", 100),
            new("Tetris", "The Tetris Company", 5),
            new("Portal 2", "Valve", 10),
            new("Stardew Valley", "ConcernedApe", 60),
            new("Hades", "Supergiant", 25),
            new("Zelda: BOTW", "Nintendo", 120)
        };

        foreach (var juego in juegosEjemplo)
        {
            gestor.AgregarJuego(juego);
        }

        return gestor;
    }

    [Fact]
    public void Constructor_DosGestoresNuevos_InicianVaciosYConListasIndependientes()
    {
        // Arrange & Act
        var g1 = new GestorVideojuegos();
        var g2 = new GestorVideojuegos();

        // Assert
        Assert.NotNull(g1.JuegosDisponibles);
        Assert.Empty(g1.JuegosDisponibles);
        Assert.NotSame(g1.JuegosDisponibles, g2.JuegosDisponibles);
    }

    [Fact]
    public void AgregarJuego_JuegoNuevoYRepetido_ActualizaCatalogoSinDuplicar()
    {
        // Arrange
        var nuevo = new Videojuego("Dark Souls", "FromSoftware", 70);

        // Act
        _gestor.AgregarJuego(nuevo);
        int trasPrimero = _gestor.JuegosDisponibles.Count;
        _gestor.AgregarJuego(nuevo);
        int trasRepetido = _gestor.JuegosDisponibles.Count;

        // Assert
        Assert.Equal(9, trasPrimero);
        Assert.Equal(9, trasRepetido);
    }

    [Fact]
    public void EliminarJuegoYEliminarPorIndice_ValidosEInvalidos_RetornaResultadoEsperado()
    {
        // Arrange
        var primero = _gestor.JuegosDisponibles[0];
        var inexistente = new Videojuego("No Existe", "Estudio", 12);

        // Act & Assert: juego inexistente mantiene 8
        Assert.False(_gestor.EliminarJuego(inexistente));
        Assert.Equal(8, _gestor.JuegosDisponibles.Count);

        // Act & Assert: eliminar por objeto válido
        Assert.True(_gestor.EliminarJuego(primero));
        Assert.Equal(7, _gestor.JuegosDisponibles.Count);
        Assert.False(_gestor.EliminarJuego(primero));
        Assert.Equal(7, _gestor.JuegosDisponibles.Count);

        // Act & Assert: eliminar por índice válido e inválido
        Assert.True(_gestor.EliminarPorIndice(0));
        Assert.Equal(6, _gestor.JuegosDisponibles.Count);
        Assert.False(_gestor.EliminarPorIndice(-1));
        Assert.False(_gestor.EliminarPorIndice(999));
        Assert.Equal(6, _gestor.JuegosDisponibles.Count);
    }

    [Fact]
    public void BuscarPorTitulo_CoincidenciaParcialSinMayusculasYSinCoincidencia_RetornaEsperado()
    {
        // Act
        var encontrados = _gestor.BuscarPorTitulo("KNIGHT");
        var vacio = _gestor.BuscarPorTitulo("xyz");

        // Assert
        Assert.Contains(encontrados, j => j.Titulo == "Hollow Knight");
        Assert.Empty(vacio);
    }

    [Fact]
    public void LimpiarCatalogo_CatalogoPoblado_DejaJuegosDisponiblesVacia()
    {
        // Act
        _gestor.LimpiarCatalogo();

        // Assert
        Assert.Empty(_gestor.JuegosDisponibles);
    }

    [Fact]
    public void CatalogoVacio_BuscarOEliminar_NoLanzaExcepcion()
    {
        // Arrange
        var gestorVacio = new GestorVideojuegos();
        var juego = new Videojuego("Celeste", "Maddy Makes Games", 8);

        // Act
        var resultados = gestorVacio.BuscarPorTitulo("Celeste");
        var eliminado = gestorVacio.EliminarJuego(juego);
        var eliminadoIndice = gestorVacio.EliminarPorIndice(0);

        // Assert
        Assert.Empty(resultados);
        Assert.False(eliminado);
        Assert.False(eliminadoIndice);
    }
}