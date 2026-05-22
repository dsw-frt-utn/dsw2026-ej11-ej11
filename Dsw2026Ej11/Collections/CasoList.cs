using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    private List<Alumno> _alumnos = new List<Alumno>();//Lista de alumnos
    public void AgregarAlumno(Alumno alumno)//Método1 para agregar alumnos a la lista
    {
        _alumnos.Add(alumno);
    }

    public List<Alumno> RetornarAlumnos()//Método2 para retornar la lista
    {
        return _alumnos;
    }

    public Alumno? BuscarAlumno(string nombre)//Método3 para buscar un alumno por nombre
    {   
        foreach (var alumno in _alumnos)//var porque no nos importa el tipo de dato, solo queremos iterar sobre la lista
        {
            if (alumno.Nombre.Equals(nombre))//Equals es un método que compara dos cadenas de texto, en este caso el nombre del alumno con el nombre que se recibe como parámetro
            {
                return alumno;
            }
        }
        return null;
    }
    
    public void EliminarAlumno(Alumno alumno)//Método4 para eliminar un alumno (debe recibir un alumno)
    {
        _alumnos.Remove(alumno);
    }

    public void EliminarAlumnoEnPosicion(int posicion)//Método5 para eliminar un alumno en una determinada posición de la lista
    {
        if (posicion >= 0 && posicion < _alumnos.Count)//Validamos que la posición sea válida
        {
            _alumnos.RemoveAt(posicion);
        }
    }
}
