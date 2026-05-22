namespace Dsw2026Ej11.Collections;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista

public class CasoList
{
   
    private List<string> _alumnos = new List<string>();

    
    public void AgregarAlumno(string nombre)
    {
        _alumnos.Add(nombre);
    }

    
    public List<string> ObtenerLista()
    {
        return _alumnos;
    }

    
    public string BuscarAlumno(string nombreABuscar)
    {
        if (_alumnos.Contains(nombreABuscar))
        {
            return nombreABuscar;
        }
        return "Alumno no encontrado";
    }

    
    public void EliminarAlumno(string alumnoAEliminar)
    {
        _alumnos.Remove(alumnoAEliminar);
    }

    public void EliminarAlumnoEnPosicion(int posicion)
    {
        if (posicion >= 0 && posicion < _alumnos.Count)
        {
            _alumnos.RemoveAt(posicion);
        }
    }
}

