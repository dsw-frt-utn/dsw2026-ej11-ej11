using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

public class CasoDictionary
{
    private Dictionary<int, Alumno> _alumnos = new Dictionary<int, Alumno>();

    public void Agregar(int legajo, Alumno alumno)
    {
        _alumnos[legajo] = alumno;
    }

    public Alumno? BuscarPorLegajo(int legajo)
    {
        _alumnos.TryGetValue(legajo, out var alumno);
        return alumno;
    }

    public Dictionary<int, Alumno> GetDiccionario()
    {
        return _alumnos;
    }

    public void Eliminar(int legajo)
    {
        _alumnos.Remove(legajo);
    }
}
