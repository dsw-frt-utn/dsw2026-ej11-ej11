namespace Dsw2026Ej11.Tests;
using Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;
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
        var alumnos = new CasoList<Alumno>();
        var alumno1 = new Alumno(100, "Juan", 8.5);
        var alumno2 = new Alumno(201, "María", 9.0);
        var alumno3 = new Alumno(302, "Pedro", 7.5);

        //Console.WriteLine("\n===AGREGANDO ALUMNOS===");
        Console.WriteLine(alumnos.AgregarAlumno(alumno1));
        Console.WriteLine(alumnos.AgregarAlumno(alumno2));
        Console.WriteLine(alumnos.AgregarAlumno(alumno3));

        Console.WriteLine("\n===LISTADO DE ALUMNOS===");
        foreach(Alumno a in alumnos.GetAlumnos() )
        {
            Console.WriteLine(a.ToString());
        }

        Console.WriteLine("\n===BUSCANDO ALUMNO===");
        Console.WriteLine(alumnos.BuscarAlumno("María"));

        Console.WriteLine("\n===BUSCANDO ALUMNO===");
        Console.WriteLine(alumnos.BuscarAlumno("Federico"));

        Console.WriteLine("\n===ELIMINANDO ALUMNO===");
        Console.WriteLine(alumnos.EliminarAlumno(alumno2));
        Console.WriteLine("\n===LISTADO DE ALUMNOS===");
        foreach(Alumno a in alumnos.GetAlumnos() )
        {
            Console.WriteLine(a.ToString());
        }

        Console.WriteLine("\n===ELIMINANDO PRIMER ALUMNO===");
        Console.WriteLine(alumnos.EliminarAlumnoEnPosicion(0));
        Console.WriteLine("\n===LISTADO DE ALUMNOS===");
        foreach(Alumno a in alumnos.GetAlumnos() )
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
        var alumnos = new CasoDictionary<Alumno>();
        var alumno1 = new Alumno(100, "Juan", 8.5);
        var alumno2 = new Alumno(201, "María", 9.0);
        var alumno3 = new Alumno(302, "Pedro", 7.5);

        //Console.WriteLine("\n===AGREGANDO ALUMNOS===");
        Console.WriteLine(alumnos.AgregarAlumno(alumno1.Id, alumno1));
        Console.WriteLine(alumnos.AgregarAlumno(alumno2.Id, alumno2));
        Console.WriteLine(alumnos.AgregarAlumno(alumno3.Id, alumno3));

        Console.WriteLine("\n===LISTADO DE ALUMNOS===");
        foreach(var a in alumnos.GetAlumnos())
        {
            Console.WriteLine(a.Value.ToString());
        }

        Console.WriteLine("\n===BUSCANDO ALUMNO===");
        Console.WriteLine(alumnos.BuscarAlumno(201));

        Console.WriteLine("\n===BUSCANDO ALUMNO===");
        Console.WriteLine(alumnos.BuscarAlumno(999));

        Console.WriteLine("\n===ELIMINANDO ALUMNO===");
        Console.WriteLine(alumnos.EliminarAlumno(302));
        Console.WriteLine("\n===LISTADO DE ALUMNOS===");
        foreach(var a in alumnos.GetAlumnos())
        {
            Console.WriteLine(a.Value.ToString());
        }
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        var Linq = new CasoLinq();
        Console.WriteLine("\n===PRIMER LIBRO===");
        var PrimerLibro = Linq.GetPrimero();
        Console.WriteLine($"{PrimerLibro.Id} - {PrimerLibro.Titulo} - {PrimerLibro.Precio:C}");

        Console.WriteLine("\n===ULTIMO LIBRO===");
        var UltimoLibro = Linq.GetUltimo();
        Console.WriteLine($"{UltimoLibro.Id} - {UltimoLibro.Titulo} - {UltimoLibro.Precio:C}");

        Console.WriteLine("\n===TOTAL PRECIOS===");
        var TotalPrecios = Linq.GetTotalPrecios();
        Console.WriteLine($"Total de precios: {TotalPrecios:C}");

        Console.WriteLine("\n===PROMEDIO PRECIOS===");
        var PromedioPrecios = Linq.GetPromedioPrecios();
        Console.WriteLine($"Promedio de precios: {PromedioPrecios:C}");

        Console.WriteLine("\n===LISTA DE LIBROS CON ID > 15===");
        var LibrosById = Linq.GetListById();
        foreach(var libro in LibrosById)
        {
            Console.WriteLine($"{libro.Id} - {libro.Titulo} - {libro.Precio:C}");
        }

        Console.WriteLine("\n===LISTA DE LIBROS===");
        var Libros = Linq.GetLibros();
        foreach(string libro in Libros)
        {
            Console.WriteLine(libro);
        }

        Console.WriteLine("\n===LIBRO CON MAYOR PRECIO===");
        var MayorPrecio = Linq.GetMayorPrecio();
        Console.WriteLine($"{MayorPrecio.Id} - {MayorPrecio.Titulo} - {MayorPrecio.Precio:C}");

        Console.WriteLine("\n===LIBRO CON MENOR PRECIO===");
        var MenorPrecio = Linq.GetMenorPrecio();
        Console.WriteLine($"{MenorPrecio.Id} - {MenorPrecio.Titulo} - {MenorPrecio.Precio:C}");

        Console.WriteLine("\n===LIBROS CON PRECIO MAYOR AL PROMEDIO===");
        var LibrosMayorPromedio = Linq.GetMayorPromedio();
        foreach(var libro in LibrosMayorPromedio)
        {
            Console.WriteLine($"{libro.Id} - {libro.Titulo} - {libro.Precio:C}");
        }

        Console.WriteLine("\n===LIBROS ORDENADOS POR TITULO DESCENDENTE===");
        var LibrosOrdenDesc = Linq.GetOrdenDescendente();
        foreach(var libro in LibrosOrdenDesc)
        {
            Console.WriteLine($"{libro.Id} - {libro.Titulo} - {libro.Precio:C}");
        }
    }
}
