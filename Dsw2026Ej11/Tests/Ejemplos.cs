using System;
using System.Collections.Generic;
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
        Console.WriteLine("=== PRUEBA CASO LIST ===");
        var casoList = new CasoList();

        var a1 = new Alumno(1, "Ariana", 9.5);
        var a2 = new Alumno(2, "Mateo", 8.0);
        var a3 = new Alumno(3, "Sofia", 10.0);

        casoList.AgregarAlumno(a1);
        casoList.AgregarAlumno(a2);
        casoList.AgregarAlumno(a3);

        Console.WriteLine("\n--- Lista actual de alumnos ---");
        foreach (var a in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(a.ToString());
        }

        Console.WriteLine("\n--- Búsqueda de alumno existente (Ariana) ---");
        var buscadoExisto = casoList.BuscarPorNombre("Ariana");
        if (buscadoExisto != null)
            Console.WriteLine($"Encontrado: {buscadoExisto}");
        else
            Console.WriteLine("No existe");

        Console.WriteLine("\n--- Búsqueda de alumno inexistente (Carlos) ---");
        var buscadoNoExisto = casoList.BuscarPorNombre("Carlos");
        if (buscadoNoExisto != null)
            Console.WriteLine($"Encontrado: {buscadoNoExisto}");
        else
            Console.WriteLine("No existe");

        Console.WriteLine("\n--- Eliminando a Mateo ---");
        casoList.EliminarAlumno(a2);
        foreach (var a in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(a.ToString());
        }

        Console.WriteLine("\n--- Eliminando elemento en posición 0 ---");
        casoList.EliminarEnPosicion(0);
        foreach (var a in casoList.ObtenerAlumnos())
        {
            Console.WriteLine(a.ToString());
        }
    }

    //Agregar 3 alumnos al diccionario

    //Listar por consola los alumnos

    //Buscar un alumno por clave y mostrar por consola

    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"

    //Eliminar un alumno por clave y listar por consola los alumnos

    public static void EjemploDictionary()
    {
        Console.WriteLine("\n=== PRUEBA CASO DICTIONARY ===");
        var casoDict = new CasoDictionary();

        var a1 = new Alumno(1, "Lucia", 7.5);
        var a2 = new Alumno(2, "Lucas", 8.5);
        var a3 = new Alumno(3, "Elena", 9.0);

        casoDict.AgregarAlumno(a1.Id, a1);
        casoDict.AgregarAlumno(a2.Id, a2);
        casoDict.AgregarAlumno(a3.Id, a3);

        Console.WriteLine("\n--- Alumnos en Diccionario ---");
        foreach (var item in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine($"Clave (ID): {item.Key} | Alumno: {item.Value}");
        }

        Console.WriteLine("\n--- Buscar por clave existente (1) ---");
        var alumnoBuscado = casoDict.BuscarPorLegajo(1);
        if (alumnoBuscado != null)
            Console.WriteLine($"Encontrado: {alumnoBuscado}");
        else
            Console.WriteLine("No existe");

        Console.WriteLine("\n--- Buscar por clave inexistente (999) ---");
        var alumnoInexistente = casoDict.BuscarPorLegajo(999);
        if (alumnoInexistente != null)
            Console.WriteLine($"Encontrado: {alumnoInexistente}");
        else
            Console.WriteLine("No existe");

        Console.WriteLine("\n--- Eliminar clave 2 ---");
        casoDict.EliminarPorLegajo(2);
        foreach (var item in casoDict.ObtenerDiccionario())
        {
            Console.WriteLine($"Clave: {item.Key} | Alumno: {item.Value}");
        }
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        Console.WriteLine("\n=== PRUEBA CASO LINQ ===");
        var casoLinq = new CasoLinq();

        var libros = new List<Libro>
        {
            new Libro(1, "Don Quijote", 1500m),
            new Libro(10, "Cien Años de Soledad", 2500m),
            new Libro(16, "El Aleph", 1800m),
            new Libro(20, "Rayuela", 3000m),
            new Libro(25, "Ficciones", 900m)
        };

        Console.WriteLine($"1. Primer libro: {casoLinq.GetPrimero(libros)?.Titulo}");
        Console.WriteLine($"2. Último libro: {casoLinq.GetUltimo(libros)?.Titulo}");
        Console.WriteLine($"3. Suma de precios: {casoLinq.GetTotalPrecios(libros):C}");
        Console.WriteLine($"4. Promedio de precios: {casoLinq.GetPromedioPrecios(libros):C}");

        Console.WriteLine("5. Libros con ID > 15:");
        foreach (var l in casoLinq.GetListById(libros))
            Console.WriteLine($"   - ID: {l.Id} | {l.Titulo}");

        Console.WriteLine("6. Lista formateada:");
        foreach (var item in casoLinq.GetLibros(libros))
            Console.WriteLine($"   - {item}");

        Console.WriteLine($"7. Libro mayor precio: {casoLinq.GetMayorPrecio(libros)?.Titulo}");
        Console.WriteLine($"8. Libro menor precio: {casoLinq.GetMenorPrecio(libros)?.Titulo}");

        Console.WriteLine("9. Libros con precio mayor al promedio:");
        foreach (var l in casoLinq.GetMayorPromedio(libros))
            Console.WriteLine($"   - {l.Titulo} ({l.Precio:C})");

        Console.WriteLine("10. Libros ordenados por título descendente:");
        foreach (var l in casoLinq.GetOrdenadosPorTituloDesc(libros))
            Console.WriteLine($"   - {l.Titulo}");
    }
}