namespace Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;
//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    private Dictionary<int, Alumno> _alumnos;

    public CasoDictionary()
    {
        _alumnos = new Dictionary<int, Alumno>();
    }

    public void AgregarAlumno(Alumno alumno)
    {
        if (!_alumnos.ContainsKey(alumno.Id))
        {
            _alumnos.Add(alumno.Id, alumno);
        }
        else
        {
            Console.WriteLine($"El alumno con legajo {alumno.Id} ya existe.");
        }
    }

    public Alumno? BuscarAlumno(int id)
    {
        if (_alumnos.TryGetValue(id, out Alumno alumno))//se usa TryGetValue para evitar excepciones si la clave no existe y out indica que se asignará el valor encontrado a la variable alumno
        {
            return alumno;
        }
        return null;
    }

    public void EliminarAlumno(int id)
    {
        _alumnos.Remove(id);
    }


    public Dictionary<int, Alumno> ObtenerAlumnos()
    {
        return _alumnos;
    }
}
