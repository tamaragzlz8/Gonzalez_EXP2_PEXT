using Juegoteca.Biblioteca.Interfaces;
using Juegoteca.Biblioteca.Modelos;
using Xunit;

namespace Juegoteca.Tests;

public class VideojuegoTests
{
    [Fact]
    public void Constructor_DatosValidos_AsignaTituloEstudioYHorasJuego()
    {
        // Arrange & Act
        var juego = new Videojuego("Hades", "Supergiant", 25);

        // Assert
        Assert.Equal("Hades", juego.Titulo);
        Assert.Equal("Supergiant", juego.Estudio);
        Assert.Equal(25, juego.HorasJuego);
    }

    [Fact]
    public void ToString_HadesSupergiant25Horas_RetornaFormatoEsperado()
    {
        // Arrange
        var juego = new Videojuego("Hades", "Supergiant", 25);

        // Act
        var texto = juego.ToString();

        // Assert
        Assert.Equal("Hades - Supergiant (25 h)", texto);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-10)]
    public void Constructor_HorasJuegoMenorOIgualACero_LanzaArgumentException(int horasInvalidas)
    {
        // Arrange, Act & Assert
        Assert.Throws<ArgumentException>(() => new Videojuego("Celeste", "Maddy Makes Games", horasInvalidas));
    }

    [Fact]
    public void Videojuego_ComoIVideojuego_ExponePropiedadesDeLaInterfaz()
    {
        // Arrange
        IVideojuego juego = new Videojuego("Tetris", "Alexey Pajitnov", 5);

        // Act & Assert
        Assert.Equal("Tetris", juego.Titulo);
        Assert.Equal("Alexey Pajitnov", juego.Estudio);
        Assert.Equal(5, juego.HorasJuego);
    }
}
