using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Tests;

    internal class Ejemplos
{
    public static void EjemploList()
    {
        CasoList casoList = new CasoList();

        // Agregar 3 alumnos
        casoList.AgregarAlumno(new Alumno(1, "Juan Pérez", 8.5));
        casoList.AgregarAlumno(new Alumno(2, "María García", 9.2));
        casoList.AgregarAlumno(new Alumno(3, "Carlos López", 7.8));

        // Listar alumnos
        Console.WriteLine("=== Lista de alumnos ===");
        foreach (var alumno in casoList.RetornarAlumnos())
            Console.WriteLine(alumno);

        // Buscar alumno que existe
        Console.WriteLine("\n=== Buscar alumno que existe ===");
        Alumno? encontrado = casoList.BuscarAlumno("María García");
        Console.WriteLine(encontrado != null ? encontrado.ToString() : "No existe");

        // Buscar alumno que no existe
        Console.WriteLine("\n=== Buscar alumno que no existe ===");
        Alumno? noEncontrado = casoList.BuscarAlumno("Pedro Ramírez");
        Console.WriteLine(noEncontrado != null ? noEncontrado.ToString() : "No existe");

        // Eliminar un alumno y listar
        Console.WriteLine("\n=== Eliminar a Carlos López ===");
        casoList.EliminarAlumno(casoList.BuscarAlumno("Carlos López")!);
        foreach (var alumno in casoList.RetornarAlumnos())
            Console.WriteLine(alumno);

        // Eliminar el primer elemento y listar
        Console.WriteLine("\n=== Eliminar primer elemento ===");
        casoList.EliminarAlumnoEnPosicion(0);
        foreach (var alumno in casoList.RetornarAlumnos())
            Console.WriteLine(alumno);
    }

    public static void EjemploDictionary()
    {
        CasoDictionary casoDictionary = new CasoDictionary();

        // Agregar 3 alumnos
        casoDictionary.AgregarAlumno(new Alumno(1, "Juan Pérez", 8.5));
        casoDictionary.AgregarAlumno(new Alumno(2, "María García", 9.2));
        casoDictionary.AgregarAlumno(new Alumno(3, "Carlos López", 7.8));

        // Listar alumnos
        Console.WriteLine("=== Lista de alumnos ===");
        foreach (var par in casoDictionary.ObtenerAlumnos())
            Console.WriteLine(par.Value);

        // Buscar alumno que existe
        Console.WriteLine("\n=== Buscar alumno con Id 2 ===");
        Alumno? encontrado = casoDictionary.BuscarAlumno(2);
        Console.WriteLine(encontrado != null ? encontrado.ToString() : "No existe");

        // Buscar alumno que no existe
        Console.WriteLine("\n=== Buscar alumno con Id 99 ===");
        Alumno? noEncontrado = casoDictionary.BuscarAlumno(99);
        Console.WriteLine(noEncontrado != null ? noEncontrado.ToString() : "No existe");

        // Eliminar un alumno y listar
        Console.WriteLine("\n=== Eliminar alumno con Id 1 ===");
        casoDictionary.EliminarAlumno(1);
        foreach (var par in casoDictionary.ObtenerAlumnos())
            Console.WriteLine(par.Value);
    }

    public static void EjemploLinq()
    {
        CasoLinq casoLinq = new CasoLinq();

        Console.WriteLine("=== Primer libro ===");
        Console.WriteLine(casoLinq.GetPrimero());

        Console.WriteLine("\n=== Último libro ===");
        Console.WriteLine(casoLinq.GetUltimo());

        Console.WriteLine("\n=== Total de precios ===");
        Console.WriteLine(casoLinq.GetTotalPrecios().ToString("C"));

        Console.WriteLine("\n=== Promedio de precios ===");
        Console.WriteLine(casoLinq.GetPromedioPrecios().ToString("C"));

        Console.WriteLine("\n=== Libros con Id mayor a 15 ===");
        foreach (var libro in casoLinq.GetListById())
            Console.WriteLine(libro.Titulo);

        Console.WriteLine("\n=== Títulos con precio ===");
        foreach (var texto in casoLinq.GetLibros())
            Console.WriteLine(texto);

        Console.WriteLine("\n=== Libro con mayor precio ===");
        Console.WriteLine(casoLinq.GetMayorPrecio().Titulo);

        Console.WriteLine("\n=== Libro con menor precio ===");
        Console.WriteLine(casoLinq.GetMenorPrecio().Titulo);

        Console.WriteLine("\n=== Libros sobre el promedio ===");
        foreach (var libro in casoLinq.GetMayorPromedio())
            Console.WriteLine($"{libro.Titulo} - {libro.Precio:C}");

        Console.WriteLine("\n=== Libros por título descendente ===");
        foreach (var libro in casoLinq.GetLibrosPorTituloDes())
            Console.WriteLine(libro.Titulo);
    }
}