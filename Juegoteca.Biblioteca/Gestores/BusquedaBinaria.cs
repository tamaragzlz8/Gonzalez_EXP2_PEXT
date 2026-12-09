using Juegoteca.Biblioteca.Modelos;

namespace Juegoteca.Biblioteca.Gestores;

public class BusquedaBinaria
{
    public static int BuscarPorTitulo(List<Videojuego> juegosDisponibles, string titulo)
    {
        if (juegosDisponibles == null || juegosDisponibles.Count == 0 || string.IsNullOrWhiteSpace(titulo))
        {
            return -1;
        }

        // Copia de la lista original ordenada manualmente por Titulo (sin OrderBy ni Sort)
        List<Videojuego> copiaOrdenada = OrdenarCopiaPorTitulo(juegosDisponibles);

        int izq = 0;
        int der = copiaOrdenada.Count - 1;

        while (izq <= der)
        {
            int medio = izq + (der - izq) / 2;
            int comparacion = string.Compare(
                copiaOrdenada[medio].Titulo,
                titulo,
                StringComparison.OrdinalIgnoreCase);

            if (comparacion == 0)
            {
                // Se devuelve el índice del juego encontrado en la lista original
                return juegosDisponibles.IndexOf(copiaOrdenada[medio]);
            }

            if (comparacion < 0)
            {
                izq = medio + 1;
            }
            else
            {
                der = medio - 1;
            }
        }

        return -1;
    }

    private static List<Videojuego> OrdenarCopiaPorTitulo(List<Videojuego> lista)
    {
        if (lista.Count <= 1)
        {
            return new List<Videojuego>(lista);
        }

        int medio = lista.Count / 2;
        List<Videojuego> izquierda = OrdenarCopiaPorTitulo(lista.GetRange(0, medio));
        List<Videojuego> derecha = OrdenarCopiaPorTitulo(lista.GetRange(medio, lista.Count - medio));

        return MezclarPorTitulo(izquierda, derecha);
    }

    private static List<Videojuego> MezclarPorTitulo(List<Videojuego> izquierda, List<Videojuego> derecha)
    {
        List<Videojuego> resultado = new List<Videojuego>(izquierda.Count + derecha.Count);
        int i = 0;
        int j = 0;

        while (i < izquierda.Count && j < derecha.Count)
        {
            int cmp = string.Compare(
                izquierda[i].Titulo,
                derecha[j].Titulo,
                StringComparison.OrdinalIgnoreCase);

            if (cmp <= 0)
            {
                resultado.Add(izquierda[i]);
                i++;
            }
            else
            {
                resultado.Add(derecha[j]);
                j++;
            }
        }

        while (i < izquierda.Count)
        {
            resultado.Add(izquierda[i]);
            i++;
        }

        while (j < derecha.Count)
        {
            resultado.Add(derecha[j]);
            j++;
        }

        return resultado;
    }
}