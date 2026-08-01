using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        var caso = new CasoList();

      
        var alumno1 = new Alumno(1, "Ana García", 8.5);
        var alumno2 = new Alumno(2, "Luis Pérez", 7.2);
        var alumno3 = new Alumno(3, "María López", 9.1);

        caso.Agregar(alumno1);
        caso.Agregar(alumno2);
        caso.Agregar(alumno3);

     
        Console.WriteLine("=== Lista de alumnos ===");
        foreach (var a in caso.ObtenerLista())
            Console.WriteLine(a);

    
        Console.WriteLine("\n=== Buscar 'Luis Pérez' ===");
        var encontrado = caso.BuscarPorNombre("Luis Pérez");
        Console.WriteLine(encontrado is not null ? encontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Buscar 'Juan Ruiz' ===");
        var noEncontrado = caso.BuscarPorNombre("Juan Ruiz");
        Console.WriteLine(noEncontrado is not null ? noEncontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Eliminar 'María López' ===");
        caso.Eliminar(alumno3);
        foreach (var a in caso.ObtenerLista())
            Console.WriteLine(a);

        Console.WriteLine("\n=== Eliminar primer elemento (posición 0) ===");
        caso.EliminarEnPosicion(0);
        foreach (var a in caso.ObtenerLista())
            Console.WriteLine(a);
    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        var caso = new CasoDictionary();

       
        caso.Agregar(new Alumno(1, "Ana García", 8.5));
        caso.Agregar(new Alumno(2, "Luis Pérez", 7.2));
        caso.Agregar(new Alumno(3, "María López", 9.1));

        Console.WriteLine("=== Diccionario de alumnos ===");
        foreach (var par in caso.ObtenerDiccionario())
            Console.WriteLine($"Clave: {par.Key} | {par.Value}");

     
        Console.WriteLine("\n=== Buscar clave 2 ===");
        var encontrado = caso.Buscar(2);
        Console.WriteLine(encontrado is not null ? encontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Buscar clave 99 ===");
        var noEncontrado = caso.Buscar(99);
        Console.WriteLine(noEncontrado is not null ? noEncontrado.ToString() : "No existe");

        Console.WriteLine("\n=== Eliminar clave 1 ===");
        caso.Eliminar(1);
        foreach (var par in caso.ObtenerDiccionario())
            Console.WriteLine($"Clave: {par.Key} | {par.Value}");
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        var caso = new CasoLinq();

        Console.WriteLine("=== 1. Primer libro ===");
        Console.WriteLine(caso.GetPrimero());

        Console.WriteLine("\n=== 2. Último libro ===");
        Console.WriteLine(caso.GetUltimo());

        Console.WriteLine("\n=== 3. Suma de precios ===");
        Console.WriteLine($"{caso.GetTotalPrecios():C}");

        Console.WriteLine("\n=== 4. Promedio de precios ===");
        Console.WriteLine($"{caso.GetPromedioPrecios():F2}");

        Console.WriteLine("\n=== 5. Libros con Id mayor a 15 ===");
        foreach (var libro in caso.GetListById())
            Console.WriteLine(libro);

        Console.WriteLine("\n=== 6. Títulos con precio en moneda ===");
        foreach (var texto in caso.GetLibros())
            Console.WriteLine(texto);

        Console.WriteLine("\n=== 7. Libro con mayor precio ===");
        Console.WriteLine(caso.GetMayorPrecio());

        Console.WriteLine("\n=== 8. Libro con menor precio ===");
        Console.WriteLine(caso.GetMenorPrecio());

        Console.WriteLine("\n=== 9. Libros con precio mayor al promedio ===");
        foreach (var libro in caso.GetMayorPromedio())
            Console.WriteLine(libro);

        Console.WriteLine("\n=== 10. Libros ordenados por título descendente ===");
        foreach (var libro in caso.GetOrdenadosPorTituloDesc())
            Console.WriteLine(libro);
    }

}
