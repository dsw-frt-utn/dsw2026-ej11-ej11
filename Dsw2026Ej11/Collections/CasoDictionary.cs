
namespace Dsw2026Ej11.Collections;

using System.Collections.Generic;
using Dsw2026Ej11.Domain;
//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    private Dictionary<int, Alumno> _alumnosDic = new Dictionary<int, Alumno>();

    public void agregarAlumno(Alumno alumno)
    {
        _alumnosDic[alumno.Id] = alumno; // Agrega o actualiza el alumno en el diccionario

    }

    public Alumno BuscarPorClave(int legajo)
    {
        if (_alumnosDic.TryGetValue(legajo, out var alumno))
        {
            return alumno;
        }
        else
        {
            Console.WriteLine("No existe");
            return null;
        }

      }

    public Dictionary<int, Alumno> RetornarDiccionario() { return _alumnosDic; }

    public void EliminarPorClave(int legajo)
    {
        if (_alumnosDic.Remove(legajo))
        {
            Console.WriteLine($"Alumno con legajo {legajo} eliminado.");
        }
        else
        {
            Console.WriteLine("No existe");
        }
    }

    }
