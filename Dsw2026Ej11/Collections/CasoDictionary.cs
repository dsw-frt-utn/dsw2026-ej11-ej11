namespace Dsw2026Ej11.Collections;

//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave

using System;
using System.Collections.Generic; 


public class CasoDictionary
{
    
    private Dictionary<int, string> _alumnosDiccionario = new Dictionary<int, string>();

    public void AgregarAlumno(int legajo, string nombre)
    {
        _alumnosDiccionario.TryAdd(legajo, nombre);
    }

    public string BuscarAlumnoPorLegajo(int legajo)
    {
        if (_alumnosDiccionario.TryGetValue(legajo, out string alumno))
        {
            return alumno; 
        }
        return "Alumno no encontrado"; 
    }

    
    public Dictionary<int, string> ObtenerDiccionario()
    {
        return _alumnosDiccionario;
    }

    
    public void EliminarAlumnoPorLegajo(int legajo)
    {
        
        _alumnosDiccionario.Remove(legajo);
    }
}