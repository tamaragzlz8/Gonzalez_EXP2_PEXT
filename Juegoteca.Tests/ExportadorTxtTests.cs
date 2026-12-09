using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;
using Juegoteca.Tests.Datos;
using Xunit;

namespace Juegoteca.Tests;

public class ExportadorTxtTests : IDisposable
{
    private readonly Usuario _usuario;
    private readonly ExportadorTxt _exportador;
    private readonly string _rutaTemporal;

    public ExportadorTxtTests()
    {
        _usuario = DatosPrueba.UsuarioConColecciones();
        _exportador = new ExportadorTxt();
        _rutaTemporal = Path.Combine(Path.GetTempPath(), $"juegoteca_test_{Guid.NewGuid()}.txt");
    }

    [Fact]
    public void ExportarATxt_UsuarioConColecciones_CreaArchivoEnRutaIndicada()
    {
        // Act
        _exportador.ExportarATxt(_usuario, _rutaTemporal);

        // Assert
        Assert.True(File.Exists(_rutaTemporal));
    }

    [Fact]
    public void ExportarATxt_UsuarioConColecciones_EscribeJugadorColeccionJuegoYHoras()
    {
        // Act
        _exportador.ExportarATxt(_usuario, _rutaTemporal);
        var contenido = File.ReadAllText(_rutaTemporal);

        // Assert
        Assert.Contains("Ana", contenido);
        Assert.Contains("Pendientes", contenido);
        Assert.Contains("Celeste", contenido);
        Assert.Contains("8", contenido);
    }

    [Fact]
    public void ExportarATxt_UsuarioSinColecciones_CreaArchivoSoloConEncabezadoSinError()
    {
        // Arrange
        var usuarioSinCol = new Usuario("Carlos");

        // Act
        _exportador.ExportarATxt(usuarioSinCol, _rutaTemporal);
        var contenido = File.ReadAllText(_rutaTemporal);

        // Assert
        Assert.True(File.Exists(_rutaTemporal));
        Assert.Contains("Carlos", contenido);
    }

    [Fact]
    public void ExportarATxt_ExportarDosVecesALaMismaRuta_SobrescribeConUltimaExportacion()
    {
        // Arrange
        _exportador.ExportarATxt(_usuario, _rutaTemporal);
        var otroUsuario = new Usuario("Sofia");
        otroUsuario.CrearColeccion("Favoritos");
        otroUsuario.AgregarJuegoAColeccion("Favoritos", new Videojuego("Tetris", "Studio", 5));

        // Act
        _exportador.ExportarATxt(otroUsuario, _rutaTemporal);
        var contenido = File.ReadAllText(_rutaTemporal);

        // Assert
        Assert.Contains("Sofia", contenido);
        Assert.Contains("Favoritos", contenido);
        Assert.DoesNotContain("Pendientes", contenido);
    }

    public void Dispose()
    {
        if (File.Exists(_rutaTemporal))
        {
            File.Delete(_rutaTemporal);
        }
    }
}