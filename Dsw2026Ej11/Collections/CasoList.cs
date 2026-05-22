namespace Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList<T> where T : Alumno
{
    private List<T> _alumnos = new List<T>();
    public string AgregarAlumno(T alumno)
    {
        _alumnos.Add(alumno);
        return $"Alumno agregado: {alumno.ToString()}";
    }
    public List<T> GetAlumnos()
    {
        return _alumnos;
    }
    public string BuscarAlumno(string nombre)
    {
        foreach (var alumno in _alumnos)
        {
            if (alumno.Nombre == nombre)
            {
                return $"Alumno encontrado: {alumno.ToString()}";
            }
        }
        return $"No existe alumno con nombre {nombre}.";
    }
    public string EliminarAlumno(T alumno)
    {
        if (_alumnos.Remove(alumno))
        {
            return $"Alumno {alumno.Nombre} eliminado.";
        }
        else
        {
            return $"No existe alumno con nombre {alumno.Nombre}.";
        }
    }
    public string EliminarAlumnoEnPosicion(int posicion)
    {
        if (posicion >= 0 && posicion < _alumnos.Count)
        {
            var alumno = _alumnos[posicion];
            _alumnos.RemoveAt(posicion);
            return $"Alumno {alumno.Nombre} eliminado.";
        }
        else
        {
            return $"No existe alumno en la posición {posicion}.";
        }
    }
}