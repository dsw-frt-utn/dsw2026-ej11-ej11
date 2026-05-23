using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;

internal class Ejemplos
{
    public static void EjemploList()
    {
        var casoList = new CasoList();

        var a1 = new Alumno(1, "Mateo Rusconi", 8.5);
        var a2 = new Alumno(2, "Maria Lopez", 9.0);
        var a3 = new Alumno(3, "Carlos Ruiz", 7.5);

        casoList.Agregar(a1);
        casoList.Agregar(a2);
        casoList.Agregar(a3);

        Console.WriteLine("=== Lista de alumnso ===");
        foreach (var a in casoList.GetLista())
            Console.WriteLine(a);

        Console.WriteLine("\n=== Buscar 'Maria Lopez' ===");
        var encontrado = casoList.BuscarPorNombre("Maria Lopez");
        Console.WriteLine(encontrado != null ? encontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Buscar 'Pedro García' ===");
        var noEncontrado = casoList.BuscarPorNombre("Pedro García");
        Console.WriteLine(noEncontrado != null ? noEncontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Eliminar 'Maria Lopez' ===");
        casoList.Eliminar(a2);
        foreach (var a in casoList.GetLista())
            Console.WriteLine(a);

        Console.WriteLine("\n=== Eliminar primer elemento ===");
        casoList.EliminarEnPosicion(0);
        foreach (var a in casoList.GetLista())
            Console.WriteLine(a);
    }

    public static void EjemploDictionary()
    {
        var casoDic = new CasoDictionary();

        casoDic.Agregar(1001, new Alumno(1, "Juan Perez", 8.5));
        casoDic.Agregar(1002, new Alumno(2, "Maria Lopez", 9.0));
        casoDic.Agregar(1003, new Alumno(3, "Carlos Ruiz", 7.5));

        Console.WriteLine("=== Diccionario de alumnos ===");
        foreach (var par in casoDic.GetDiccionario())
            Console.WriteLine($"Legajo {par.Key}: {par.Value}");

        Console.WriteLine("\n=== Buscar legajo 1002 ===");
        var encontrado = casoDic.BuscarPorLegajo(1002);
        Console.WriteLine(encontrado != null ? encontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Buscar legajo 9999 ===");
        var noEncontrado = casoDic.BuscarPorLegajo(9999);
        Console.WriteLine(noEncontrado != null ? noEncontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Eliminar legajo 1001 ===");
        casoDic.Eliminar(1001);
        foreach (var par in casoDic.GetDiccionario())
            Console.WriteLine($"Legajo {par.Key}: {par.Value}");
    }

    public static void EjemploLinq()
    {
        var casoLinq = new CasoLinq();

        Console.WriteLine("=== Primer libro ===");
        Console.WriteLine(casoLinq.GetPrimero().Titulo);

        Console.WriteLine("\n=== Último libro ===");
        Console.WriteLine(casoLinq.GetUltimo().Titulo);

        Console.WriteLine("\n=== Total precios ===");
        Console.WriteLine($"{casoLinq.GetTotalPrecios():C}");

        Console.WriteLine("\n=== Promedio precios ===");
        Console.WriteLine($"{casoLinq.GetPromedioPrecios():C}");

        Console.WriteLine("\n=== Libros con ID > 15 ===");
        foreach (var l in casoLinq.GetListById())
            Console.WriteLine(l.Titulo);

        Console.WriteLine("\n=== Libros con título y precio ===");
        foreach (var s in casoLinq.GetLibros())
            Console.WriteLine(s);

        Console.WriteLine("\n=== Libro más caro ===");
        Console.WriteLine(casoLinq.GetMayorPrecio().Titulo);

        Console.WriteLine("\n=== Libro más barato ===");
        Console.WriteLine(casoLinq.GetMenorPrecio().Titulo);

        Console.WriteLine("\n=== Libros con precio mayor al promedio ===");
        foreach (var l in casoLinq.GetMayorPromedio())
            Console.WriteLine(l.Titulo);

        Console.WriteLine("\n=== Libros ordenados por título DESC ===");
        foreach (var l in casoLinq.GetLibrosOrdenados())
            Console.WriteLine(l.Titulo);
    }
}
