using Juegoteca.Biblioteca.Modelos;
using Xunit;

namespace Juegoteca.Tests;

public class UsuarioTests
{
    private readonly Usuario _usuario;
    private readonly Videojuego _juegoA;
    private readonly Videojuego _juegoB;

    public UsuarioTests()
    {
        _usuario = new Usuario("Ana");
        _juegoA = new Videojuego("Celeste", "Maddy Makes Games", 8);
        _juegoB = new Videojuego("Hades", "Supergiant", 25);
    }

    [Fact]
    public void Constructor_NombreValido_AsignaNombreEInicializaColeccionesVacio()
    {
        // Assert
        Assert.Equal("Ana", _usuario.Nombre);
        Assert.NotNull(_usuario.Colecciones);
        Assert.Empty(_usuario.Colecciones);
    }

    [Fact]
    public void CrearColeccion_NombreNuevo_CreaListaVaciaYRepetidoLanzaInvalidOperationException()
    {
        // Arrange & Act
        _usuario.CrearColeccion("Pendientes");

        // Assert creación
        Assert.True(_usuario.Colecciones.ContainsKey("Pendientes"));
        Assert.Empty(_usuario.Colecciones["Pendientes"]);

        // Act & Assert duplicado
        Assert.Throws<InvalidOperationException>(() => _usuario.CrearColeccion("Pendientes"));
    }

    [Fact]
    public void AgregarJuegoAColeccion_JuegoDuplicadoOColleccionInexistente_ValidaCorrectamente()
    {
        // Arrange
        _usuario.CrearColeccion("Pendientes");

        // Act: agregar dos veces el mismo juego
        _usuario.AgregarJuegoAColeccion("Pendientes", _juegoA);
        _usuario.AgregarJuegoAColeccion("Pendientes", _juegoA);

        // Assert sin duplicados en la colección
        var lista = _usuario.ObtenerColeccion("Pendientes");
        Assert.Single(lista);
        Assert.Contains(_juegoA, lista);

        // Assert colección inexistente
        Assert.Throws<KeyNotFoundException>(() => _usuario.AgregarJuegoAColeccion("NoExiste", _juegoB));
    }

    [Fact]
    public void ContarJuegos_ConDosColeccionesYSinColecciones_RetornaTotalEsperado()
    {
        // Arrange: sin colecciones
        var totalInicial = _usuario.ContarJuegos();

        // Act: dos colecciones con un juego cada una
        _usuario.CrearColeccion("Pendientes");
        _usuario.CrearColeccion("Completados");
        _usuario.AgregarJuegoAColeccion("Pendientes", _juegoA);
        _usuario.AgregarJuegoAColeccion("Completados", _juegoB);

        // Assert
        Assert.Equal(0, totalInicial);
        Assert.Equal(2, _usuario.ContarJuegos());
    }

    [Fact]
    public void ObtenerYEliminarColeccion_ColeccionExistente_RetornaListaYBooleanosEsperados()
    {
        // Arrange
        _usuario.CrearColeccion("Pendientes");
        _usuario.AgregarJuegoAColeccion("Pendientes", _juegoA);

        // Act
        var obtenida = _usuario.ObtenerColeccion("Pendientes");
        var primeraEliminacion = _usuario.EliminarColeccion("Pendientes");
        var segundaEliminacion = _usuario.EliminarColeccion("Pendientes");

        // Assert
        Assert.Single(obtenida);
        Assert.True(primeraEliminacion);
        Assert.False(segundaEliminacion);
    }

    [Fact]
    public void CrearColeccion_EnUnUsuario_NoAfectaAOtroUsuario()
    {
        // Arrange
        var otroUsuario = new Usuario("Luis");

        // Act
        _usuario.CrearColeccion("Pendientes");

        // Assert
        Assert.True(_usuario.Colecciones.ContainsKey("Pendientes"));
        Assert.False(otroUsuario.Colecciones.ContainsKey("Pendientes"));
    }
}