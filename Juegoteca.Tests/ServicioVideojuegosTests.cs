using Juegoteca.Biblioteca.Gestores;
using Juegoteca.Biblioteca.Modelos;
using Juegoteca.Biblioteca.Servicios;
using Juegoteca.Tests.Datos;
using Xunit;

namespace Juegoteca.Tests;

public class ServicioVideojuegosTests
{
    private readonly GestorVideojuegos _gestor;
    private readonly ExportadorPrueba _exportadorPrueba;
    private readonly ServicioVideojuegos _servicio;

    public ServicioVideojuegosTests()
    {
        _gestor = DatosPrueba.GestorPoblado();
        _exportadorPrueba = new ExportadorPrueba();
        _servicio = new ServicioVideojuegos(_gestor, _exportadorPrueba);
    }

    [Fact]
    public void Constructor_DependenciasValidasONull_AsignaOLanzaArgumentNullException()
    {
        // Assert constructor válido
        Assert.Same(_gestor, _servicio.Gestor);
        Assert.Same(_exportadorPrueba, _servicio.Exportador);
        Assert.NotNull(_servicio.Usuarios);
        Assert.Empty(_servicio.Usuarios);

        // Assert dependencias null
        Assert.Throws<ArgumentNullException>(() => new ServicioVideojuegos(null!, _exportadorPrueba));
        Assert.Throws<ArgumentNullException>(() => new ServicioVideojuegos(_gestor, null!));
    }

    [Fact]
    public void RegistrarUsuarioYContarUsuarios_JugadorNuevo_AgregaYActualizaConteo()
    {
        // Act
        var registrado = _servicio.RegistrarUsuario("Ana");

        // Assert
        Assert.Equal("Ana", registrado.Nombre);
        Assert.Equal(1, _servicio.ContarUsuarios());
        Assert.Contains(registrado, _servicio.Usuarios);
    }

    [Fact]
    public void BuscarUsuario_MayusculasYNoRegistrado_RetornaUsuarioONull()
    {
        // Arrange
        _servicio.RegistrarUsuario("Ana");

        // Act
        var encontrada = _servicio.BuscarUsuario("ANA");
        var inexistente = _servicio.BuscarUsuario("Inexistente");

        // Assert
        Assert.NotNull(encontrada);
        Assert.Equal("Ana", encontrada!.Nombre);
        Assert.Null(inexistente);
    }

    [Fact]
    public void EliminarUsuario_ExistenteYNoExistente_ActualizaListaYRetornaBooleano()
    {
        // Arrange
        _servicio.RegistrarUsuario("Ana");

        // Act & Assert
        Assert.True(_servicio.EliminarUsuario("Ana"));
        Assert.Equal(0, _servicio.ContarUsuarios());
        Assert.False(_servicio.EliminarUsuario("Ana"));
    }

    [Fact]
    public void OrdenarCatalogo_QuickMergeYAlgoritmoInvalido_OrdenaOLanzaArgumentException()
    {
        // Act
        _servicio.OrdenarCatalogo("quick");
        var primeroQuick = _servicio.Gestor.JuegosDisponibles[0].Titulo;

        var gestorMerge = DatosPrueba.GestorPoblado();
        var servicioMerge = new ServicioVideojuegos(gestorMerge, _exportadorPrueba);
        servicioMerge.OrdenarCatalogo("merge");
        var primeroMerge = servicioMerge.Gestor.JuegosDisponibles[0].Titulo;

        // Assert
        Assert.Equal("Tetris", primeroQuick);
        Assert.Equal("Tetris", primeroMerge);
        Assert.Throws<ArgumentException>(() => _servicio.OrdenarCatalogo("burbuja"));
    }

    [Fact]
    public void OrdenarColeccionYCalcularHoras_HadesYCeleste_OrdenaYRetornaSuma33()
    {
        // Arrange
        var usuario = _servicio.RegistrarUsuario("Ana");
        usuario.CrearColeccion("Pendientes");
        usuario.AgregarJuegoAColeccion("Pendientes", new Videojuego("Hades", "Supergiant", 25));
        usuario.AgregarJuegoAColeccion("Pendientes", new Videojuego("Celeste", "Maddy Makes Games", 8));

        // Act
        var totalHoras = _servicio.OrdenarColeccionYCalcularHoras(usuario, "Pendientes");
        var coleccion = usuario.ObtenerColeccion("Pendientes");

        // Assert
        Assert.Equal(33, totalHoras);
        Assert.Equal("Celeste", coleccion[0].Titulo);
    }

    [Fact]
    public void ExportarColecciones_ConExportadorPrueba_LlamaUnaVezConUsuarioYRuta()
    {
        // Arrange
        var usuario = DatosPrueba.UsuarioConColecciones();
        var ruta = @"C:\temp\salida_ana.txt";

        // Act
        _servicio.ExportarColecciones(usuario, ruta);

        // Assert
        Assert.Equal(1, _exportadorPrueba.VecesExportado);
        Assert.Same(usuario, _exportadorPrueba.UltimoUsuario);
        Assert.Equal(ruta, _exportadorPrueba.UltimaRuta);
    }
}
