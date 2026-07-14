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
        CasoList lista = new CasoList();

        Alumno a1 = new Alumno(1, "Martina", 8.5);
        Alumno a2 = new Alumno(2, "Renata", 9.0);
        Alumno a3 = new Alumno(3, "Manuela", 7.8);

        lista.AgregarAlumno(a1);
        lista.AgregarAlumno(a2);
        lista.AgregarAlumno(a3);

        Console.WriteLine("LISTA DE ALUMNOS");

        foreach (Alumno alumno in lista.ObtenerAlumnos())
        {
            Console.WriteLine(alumno);
        }
        Console.WriteLine("\nBUSCAR ALUMNO EXISTENTE");
        Alumno? encontrado = lista.BuscarPorNombre("Martina");
        if (encontrado != null)
        {
            Console.WriteLine(encontrado);
        }
        Console.WriteLine("\nBUSCAR ALUMNO INEXISTENTE");
        Alumno? inexistente = lista.BuscarPorNombre("Carlos");
        if (inexistente == null)
        {
            Console.WriteLine("No existe");
        }
        Console.WriteLine("\nELIMINAR ALUMNO");
        lista.EliminarAlumno(a2);
        foreach (Alumno alumno in lista.ObtenerAlumnos())
        {
            Console.WriteLine(alumno);
        }
        Console.WriteLine("\nELIMINAR PRIMER ELEMENTO");
        lista.EliminarPorPosicion(0);
        foreach (Alumno alumno in lista.ObtenerAlumnos())
        {
            Console.WriteLine(alumno);
        }
    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        CasoDictionary diccionario = new CasoDictionary();

        Alumno a1 = new Alumno(1, "Martina", 8.5);
        Alumno a2 = new Alumno(2, "Renata", 9.0);
        Alumno a3 = new Alumno(3, "Manuela", 7.8);

        diccionario.AgregarAlumno(a1);
        diccionario.AgregarAlumno(a2);
        diccionario.AgregarAlumno(a3);

        Console.WriteLine("DICCIONARIO DE ALUMNOS");
        foreach (var alumno in diccionario.ObtenerDiccionario())
        {
            Console.WriteLine(alumno.Value);
        }
        Console.WriteLine("\nBUSCAR ALUMNO POR ID");
        Alumno? encontrado = diccionario.BuscarAlumno(2);
        if (encontrado != null)
        {
            Console.WriteLine(encontrado);
        }
        Console.WriteLine("\nBUSCAR ALUMNO INEXISTENTE");
        Alumno? inexistente = diccionario.BuscarAlumno(10);
        if (inexistente == null)
        {
            Console.WriteLine("No existe");
        }
        Console.WriteLine("\nELIMINAR ALUMNO");
        diccionario.EliminarAlumno(2);
        foreach (var alumno in diccionario.ObtenerDiccionario())
        {
            Console.WriteLine(alumno.Value);
        }

    }

    public static void EjemploLinq()
    {
        CasoLinq linq = new CasoLinq();

        Console.WriteLine("PRIMER LIBRO");
        Console.WriteLine(linq.GetPrimero());

        Console.WriteLine("\nULTIMO LIBRO");
        Console.WriteLine(linq.GetUltimo());

        Console.WriteLine("\nTOTAL PRECIOS");
        Console.WriteLine(linq.GetTotalPrecios());

        Console.WriteLine("\nPROMEDIO PRECIOS");
        Console.WriteLine(linq.GetPromedioPrecios());

        Console.WriteLine("\nLIBROS CON ID > 15");
        foreach (Libro libro in linq.GetListById())
        {
            Console.WriteLine(libro);
        }
        Console.WriteLine("\nLISTA ACTUALIZADA");
        foreach (string libro in linq.GetLibros())
        {
            Console.WriteLine(libro);
        }
        Console.WriteLine("\nLIBRO MÁS CARO");
        Console.WriteLine(linq.GetMayorPrecio());

        Console.WriteLine("\nLIBRO MÁS BARATO");
        Console.WriteLine(linq.GetMenorPrecio());

        Console.WriteLine("\nLIBROS MAYORES AL PROMEDIO");
        foreach (Libro libro in linq.GetMayorPromedio())
        {
            Console.WriteLine(libro);
        }
        Console.WriteLine("\nLIBROS ORDENADOS DESCENDENTE");
        foreach (Libro libro in linq.GetLibrosOrdenadosPorTituloDesc())
        {
            Console.WriteLine(libro);
        }
    }
}
