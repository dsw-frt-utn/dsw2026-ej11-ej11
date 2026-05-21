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
        
   
        Console.WriteLine("--- EJECUTANDO EJEMPLO LIST ---"); // Agregá esta línea
        var casoList = new CasoList();
        // ... resto de tu código
    

        
       casoList.Agregar(new Alumno(1, "Nacho", 8.5));
       casoList.Agregar(new Alumno(2, "Juan", 7.0));
       casoList.Agregar(new Alumno(3, "Maria", 9.0));

        Console.WriteLine("Lista Inicial:");
             foreach (var a in casoList.retornarLista())
                 {
                     Console.WriteLine(a); // Esto usa el ToString() que ya tiene Alumno
                 }

        Console.WriteLine("\nBuscando a Nacho:");
             var alumno = casoList.BuscarPorNombre("Nacho");
             Console.WriteLine(alumno != null ? alumno.ToString() : "No existe");
        
        // 5. Eliminar el primero (posición 0) y mostrar
        Console.WriteLine("\nEliminando el primero:");
            casoList.EliminarPorPosicion(0);
             foreach (var a in casoList.retornarLista()) Console.WriteLine(a);

    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        var casoDic = new CasoDictionary();
        
         // 1. Agregar 3
         casoDic.agregarAlumno(new Alumno(10, "Carlos", 6.5));
             casoDic.agregarAlumno(new Alumno(20, "Ana", 9.8));
             casoDic.agregarAlumno(new Alumno(30, "Pedro", 5.5));
        
        // 2. Mostrar todos
        Console.WriteLine("Diccionario de Alumnos:");
             foreach (var par in casoDic.RetornarDiccionario())
                 {
                     Console.WriteLine($"Legajo: {par.Key} - Alumno: {par.Value}");
                 }
        
        // 3. Buscar existente
        Console.WriteLine("\nBuscando legajo 20:");
             var a = casoDic.BuscarPorClave(20);
             Console.WriteLine(a != null ? a.ToString() : "No existe");
        
        // 4. Buscar NO existente
        Console.WriteLine("\nBuscando legajo 99:");
             var noExiste = casoDic.BuscarPorClave(99);
             Console.WriteLine(noExiste != null ? noExiste.ToString() : "No existe");
        
       // 5. Eliminar y mostrar
        Console.WriteLine("\nEliminando legajo 10 y mostrando de nuevo:");
             casoDic.EliminarPorClave(10);
             foreach (var par in casoDic.RetornarDiccionario())
                 {
                     Console.WriteLine($"Legajo: {par.Key} - Alumno: {par.Value}");
                }
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {
        var casoLinq = new CasoLinq();

        Console.WriteLine("--- EJECUTANDO EJEMPLO LINQ ---");
        Console.WriteLine("Primer libro:");
        Console.WriteLine(casoLinq.GetPrimero());

        Console.WriteLine("\nÚltimo libro:");
        Console.WriteLine(casoLinq.GetUltimo());

        Console.WriteLine("\nTotal de precios:");
        Console.WriteLine(casoLinq.GetTotalPrecios());

        Console.WriteLine("\nPromedio de precios:");
        Console.WriteLine(casoLinq.GetPromedioPrecios());

        Console.WriteLine("\nLibros con Id mayor a 15:");
        foreach (var l in casoLinq.GetListById())
            Console.WriteLine(l);

        Console.WriteLine("\nLibros con título y precio en formato moneda:");
        foreach (var l in casoLinq.GetLibros())
            Console.WriteLine(l);

        Console.WriteLine("\nLibro con el precio más alto:");
        Console.WriteLine(casoLinq.GetMayorPrecio());

        Console.WriteLine("\nLibro con el precio más bajo:");
        Console.WriteLine(casoLinq.GetMenorPrecio());

        Console.WriteLine("\nLibros con precio mayor al promedio:");
        foreach (var l in casoLinq.GetMayorPromedio())
            Console.WriteLine(l);

        Console.WriteLine("\nLibros ordenados por título de forma descendente:");
        foreach (var l in casoLinq.GetOrdenadosPorTituloDesc())
            Console.WriteLine(l);
    }
}
