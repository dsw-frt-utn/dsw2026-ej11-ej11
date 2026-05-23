using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave


public class CasoDictionary
{
    private readonly Dictionary<int, Alumno> _alumnos = new();

    public void Agregar(Alumno alumno)
    {
        _alumnos[alumno.Id] = alumno;
    }

    public Alumno? Buscar(int legajo)
    {
        _alumnos.TryGetValue(legajo, out var alumno);
        return alumno;
    }

    public Dictionary<int, Alumno> ObtenerDiccionario()
    {
        return _alumnos;
    }

    public bool Eliminar(int legajo)
    {
        return _alumnos.Remove(legajo);
    }
}


