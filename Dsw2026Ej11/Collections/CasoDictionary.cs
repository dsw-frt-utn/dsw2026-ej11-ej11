using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

// 1. Crear un diccionario donde la clave sea el legajo y el valor el alumno
// 2. Incluir un método para agregar un alumno al diccionario
// 3. Incluir un método para buscar un alumno utilizando la clave
// 4. Incluir un método para retornar el diccionario
// 5. Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    // Desarollo del 1. Crear un diccionario donde la clave sea el legajo y el valor el alumno
    private Dictionary<int, Alumno> alumnos = new Dictionary<int, Alumno>();

    // Desarollo del 2. Incluir un método para agregar un alumno al diccionario
    public void AgregarAlumno(Alumno alumno)
    {
        if (!alumnos.ContainsKey(alumno.Id))
        {
            alumnos.Add(alumno.Id, alumno);
        }
        else
        {
            Console.WriteLine($"El alumno con legajo {alumno.Id} ya existe.");
        }
    }

    //Desarollo del 3. Incluir un método para buscar un alumno utilizando la clave
    public Alumno? BuscarAlumno(int id)
    {
        if (alumnos.TryGetValue(id, out Alumno alumno))
        {
            return alumno;
        }
        return null;
    }

    //Desarollo del 4. Incluir un método para retornar el diccionario
    public Dictionary<int, Alumno> ObtenerAlumnos()
    {
        return alumnos;
    }

    //Desarollo del 5. Incluir un método para eliminar un alumno utilizando la clave
    public bool EliminarAlumno(int id)
    {
        return alumnos.Remove(id);
    }
}
