using Dsw2026Ej11.Domain;
using System;

namespace Dsw2026Ej11.Collections;

//1. Crear un campo que represente una lista de alumnos (List<>)
//2. Incluir un método para agregar alumnos a la lista
//3. Incluir un método para retornar la lista
//4. Incluir un método para buscar un alumno por nombre
//5. Incluir un método para eliminar un alumno (debe recibir un alumno)
//6. Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    // Desarrollo el 1. Crear un campo que represente una lista de alumnos (List<>)
    List<Alumno> alumnos = new List<Alumno>();

    // Desarrollo del 2. Incluir un método para agregar alumnos a la lista
    public void AgregarAlumno(Alumno alumno)
    {
        if (!alumnos.Any(a => a.Id == alumno.Id))
        {
            alumnos.Add(alumno);
        }
        else
        {
            Console.WriteLine($"El alumno con legajo {alumno.Id} ya existe.");
        }
    }

    // Desarrollo del 3. Incluir un método para retornar la lista
    public List<Alumno> ObtenerAlumnos()
    {
        return alumnos;
    }

    // Desarrollo del 4. Incluir un método para buscar un alumno por nombre
    public Alumno? BuscarAlumno(string nombre)
    {
        if (string.IsNullOrWhiteSpace(nombre))
        {
            return null;
        }
        return alumnos.Find(alumno => alumno.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));
    }

    // Desarrollo del 5. Incluir un método para eliminar un alumno (debe recibir un alumno)
    public bool EliminarAlumno(Alumno alumno)
    {
        return alumnos.Remove(alumno);
    }

    // Desarrollo del 6. Incluir un método para eliminar un alumno en una determinada posición de la lista
    public bool EliminarAlumnoPorPosicion(int posicion)
    {
        if (posicion >= 0 && posicion < alumnos.Count)
        {
            alumnos.RemoveAt(posicion);
            return true;
        }
        return false;
    }
}
