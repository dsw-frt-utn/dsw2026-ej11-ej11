namespace Dsw2026Ej11.Tests;


using Dsw2026Ej11.Collections; /
using global::Dsw2026Ej11.Collections;
using System;
using System.Collections.Generic;


internal class Ejemplos
{
    public static void EjemploList()
    {
        Console.WriteLine("-- EJEMPLO DE LISTAS --");
        CasoList casoList = new CasoList();

        
        casoList.AgregarAlumno("Nicolas");
        casoList.AgregarAlumno("Jose");
        casoList.AgregarAlumno("Matias");

        Console.WriteLine("Alumnos iniciales:");
        foreach (var alumno in casoList.ObtenerLista())
        {
            Console.WriteLine($"- {alumno}");
        }

        Console.WriteLine("\nBuscando a 'Jose':");
        string encontrado = casoList.BuscarAlumno("Jose");
        Console.WriteLine($"Resultado: {encontrado}");

        Console.WriteLine("\nBuscando a 'Carlos':");
        string noEncontrado = casoList.BuscarAlumno("Carlos");
        if (noEncontrado == "Alumno no encontrado")
        {
            Console.WriteLine("No existe");
        }
        else
        {
            Console.WriteLine($"Resultado: {noEncontrado}");
        }

        Console.WriteLine("\nEliminando a 'Matias' y listando:");
        casoList.EliminarAlumno("Matias");
        foreach (var alumno in casoList.ObtenerLista())
        {
            Console.WriteLine($"- {alumno}");
        }

        Console.WriteLine("\nEliminando el primer elemento (posicion 0) y listando:");
        casoList.EliminarAlumnoEnPosicion(0);
        foreach (var alumno in casoList.ObtenerLista())
        {
            Console.WriteLine($"- {alumno}");
        }
    }

    public static void EjemploDictionary()
    {
        Console.WriteLine("\n--- EJEMPLO DE DICCIONARIOS ---");
        CasoDictionary casoDict = new CasoDictionary();

        casoDict.AgregarAlumno(101, "Nicolas");
        casoDict.AgregarAlumno(102, "Jose");
        casoDict.AgregarAlumno(103, "Matias");

        Console.WriteLine("Alumnos en el diccionario:");
        foreach (var par in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine($"Legajo: {par.Key} - Alumno: {par.Value}");
        }

        Console.WriteLine("\nBuscando legajo 102:");
        string alumnoEncontrado = casoDict.BuscarAlumnoPorLegajo(102);
        Console.WriteLine($"Resultado: {alumnoEncontrado}");

        Console.WriteLine("\nBuscando legajo 999:");
        string alumnoInexistente = casoDict.BuscarAlumnoPorLegajo(999);
        if (alumnoInexistente == "Alumno no encontrado")
        {
            Console.WriteLine("No existe");
        }
        else
        {
            Console.WriteLine($"Resultado: {alumnoInexistente}");
        }

        Console.WriteLine("\nEliminando legajo 103 y listando:");
        casoDict.EliminarAlumnoPorLegajo(103);
        foreach (var par in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine($"Legajo: {par.Key} - Alumno: {par.Value}");
        }
    }

    public static void EjemploLinq()
    {
        Console.WriteLine("\n--- EJEMPLO DE LINQ ---");

        List<Libro> listaLibrosPrueba = new List<Libro>
        {
            new Libro { Id = 5, Titulo = "C# Avanzado", Precio = 1500.50m },
            new Libro { Id = 20, Titulo = "Aprende Git en 20 minutos", Precio = 800.00m },
            new Libro { Id = 25, Titulo = "Estructuras de Datos", Precio = 2300.00m }
        };

        CasoLinq casoLinq = new CasoLinq(listaLibrosPrueba);

        Console.WriteLine($"1. Primer libro: {casoLinq.GetPrimero()?.Titulo}");
        Console.WriteLine($"2. Ultimo libro: {casoLinq.GetUltimo()?.Titulo}");
        Console.WriteLine($"3. Total de precios: {casoLinq.GetTotalPrecios():C}");
        Console.WriteLine($"4. Promedio de precios: {casoLinq.GetPromedioPrecios():C}");

        Console.WriteLine("5. Libros con Id mayor a 15:");
        foreach (var libro in casoLinq.GetListById())
        {
            Console.WriteLine($"   - Id: {libro.Id}, Titulo: {libro.Titulo}");
        }

        Console.WriteLine("6. Lista formateada como moneda:");
        foreach (var textoLibro in casoLinq.GetLibros())
        {
            Console.WriteLine($"   {textoLibro}");
        }

        Console.WriteLine($"7. Mayor precio: {casoLinq.GetMayorPrecio()?.Titulo} ({casoLinq.GetMayorPrecio()?.Precio:C})");
        Console.WriteLine($"8. Menor precio: {casoLinq.GetMenorPrecio()?.Titulo} ({casoLinq.GetMenorPrecio()?.Precio:C})");

        Console.WriteLine("9. Libros con precio mayor al promedio:");
        foreach (var libro in casoLinq.GetMayorPromedio())
        {
            Console.WriteLine($"   - {libro.Titulo} ({libro.Precio:C})");
        }

        Console.WriteLine("10. Libros ordenados por titulo descendente:");
        foreach (var libro in casoLinq.GetLibrosOrdenadosPorTituloDesc())
        {
            Console.WriteLine($"    - {libro.Titulo}");
        }
    }
}
