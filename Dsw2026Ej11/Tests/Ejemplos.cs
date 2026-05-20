using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;
using System.Security.Cryptography.X509Certificates;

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
        CasoList casoList = new CasoList();

        // Agregar alumnos a la lista
        casoList.AgregarAlumno(new Alumno(60598, "Juan", 9.8));
        casoList.AgregarAlumno(new Alumno(60599, "Maria", 8.5));
        casoList.AgregarAlumno(new Alumno(60600, "Pedro", 7.2));

        // Listar por consola los alumnos
        Console.WriteLine("Alumnos en la Lista:\n");
        foreach (var item in casoList.ObtenerAlumnos())
        {
            Console.WriteLine($"ID: {item.Id}, Nombre: {item.Nombre}, Promedio: {item.Promedio}");
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

        // Buscar por nombre un alumno que exista y mostrar por consola
        Console.Clear();
        Console.WriteLine("Buscar alumno con nombre Maria:\n");
        Alumno? alumnoBuscado = casoList.BuscarAlumno("Maria");

        if (alumnoBuscado != null)
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine($"ID: {alumnoBuscado.Id}, Nombre: {alumnoBuscado.Nombre}, Promedio: {alumnoBuscado.Promedio}");
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

        // Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
        Console.Clear();
        Console.WriteLine("Buscar alumno con nombre Tadeo:\n");
        Alumno? alumno = casoList.BuscarAlumno("Tadeo");
        if (alumno == null)
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("No existe");
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

        // Eliminar un alumno y listar por consola los alumnos
        Console.Clear();
        Console.WriteLine("Eliminar alumno con ID 60598:\n");
        if (casoList.EliminarAlumno(new Alumno(60598, "Juan", 9.8)))
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Alumno eliminado exitosamente.\n");
        }
        else
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("No se pudo eliminar el alumno.\n");
        }
        System.Threading.Thread.Sleep(1000);
        Console.WriteLine("Alumnos en la lista después de la eliminación:\n");
        foreach (var item in casoList.ObtenerAlumnos())
        {
            Console.WriteLine($"ID: {item.Id}, Nombre: {item.Nombre}, Promedio: {item.Promedio}");
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

        // Eliminar el primer elemento de la lista y listar por consola los alumnos
        Console.Clear();
        Console.WriteLine("Eliminar el primer alumno de la lista:\n");
        if (casoList.EliminarAlumnoPorPosicion(0))
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Primer alumno eliminado correctamente.\n");
        }
        else
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("No se pudo eliminar.\n");
        }
        System.Threading.Thread.Sleep(1000);
        Console.WriteLine("Alumnos en la lista después de la eliminación:\n");
        foreach (var item in casoList.ObtenerAlumnos())
        {
            Console.WriteLine($"ID: {item.Id}, Nombre: {item.Nombre}, Promedio: {item.Promedio}");
        }

    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        CasoDictionary casoDictionary = new CasoDictionary();

        // Agregar alumnos al diccionario
        casoDictionary.AgregarAlumno(new Alumno(60598, "Juan", 9.8));
        casoDictionary.AgregarAlumno(new Alumno(60599, "Maria", 8.5));
        casoDictionary.AgregarAlumno(new Alumno(60600, "Pedro", 7.2));

        // Listar por consola los alumnos
        Console.WriteLine("Alumnos en el diccionario:\n");
        foreach (var item in casoDictionary.ObtenerAlumnos())
        {
            Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value.Nombre}, Promedio: {item.Value.Promedio}");
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

        // Buscar un alumno por clave y mostrar por consola
        Console.Clear();
        Console.WriteLine("Buscar alumno con ID 60599:\n");
        Alumno? alumnoBuscado = casoDictionary.BuscarAlumno(60599);

        if (alumnoBuscado != null)
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine(alumnoBuscado);
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

        // Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
        Console.Clear();
        Console.WriteLine("Buscar alumno con ID 60601:\n");
        Alumno? alumno = casoDictionary.BuscarAlumno(60601);
        if (alumno == null)
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("No existe");
        }

        Console.WriteLine("\nPresione una tecla para continuar...");
        Console.ReadKey();

        // Eliminar un alumno por clave y listar por consola los alumnos
        Console.Clear();
        Console.WriteLine("Eliminar alumno con ID 60598:\n");
        if (casoDictionary.EliminarAlumno(60598))
        {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("Alumno eliminado exitosamente.\n");
        }
        else {
            System.Threading.Thread.Sleep(500);
            Console.WriteLine("No se pudo eliminar el alumno.\n");
        }
        System.Threading.Thread.Sleep(1000);
        Console.WriteLine("Alumnos en el diccionario después de la eliminación:\n");
        foreach (var item in casoDictionary.ObtenerAlumnos())
        {
            Console.WriteLine($"ID: {item.Key}, Nombre: {item.Value.Nombre}, Promedio: {item.Value.Promedio}");
        }
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {

    }
}
