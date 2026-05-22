namespace Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;
//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary<T> where T : Alumno
{
    private Dictionary<int, T> _alumnos = new Dictionary<int, T>();

    public string AgregarAlumno(int legajo, T alumno)
    {
        _alumnos[legajo] = alumno;
        return $"Alumno con legajo {legajo} agregado. Nombre: {alumno.Nombre}";
    }
    public string BuscarAlumno(int legajo)
    {
        foreach (var alumno in _alumnos)
        {
            if (alumno.Key == legajo)
            {
                return $"Alumno encontrado: {alumno.Value.ToString()}";
            }
        }
        return $"No existe alumno con legajo {legajo}.";
    }
    public Dictionary<int, T> GetAlumnos()
    {
        return _alumnos;
    }

    public string EliminarAlumno(int legajo)
    {
        bool existeAlumno = false;

        foreach (var alumno in _alumnos)
        {
            if (alumno.Key == legajo)
            {
                _alumnos.Remove(legajo);
                existeAlumno = true;
            }
        }
        if (existeAlumno == true)
        {
            return $"Alumno con legajo {legajo} eliminado.";
        }
        else
        {
            return $"No existe alumno con legajo {legajo}.";
        }
    } 
}
