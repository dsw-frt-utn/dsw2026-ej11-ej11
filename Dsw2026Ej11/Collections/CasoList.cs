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
        private readonly List<Alumno> _alumnos = new();

      
        public void Agregar(Alumno alumno) =>
            _alumnos.Add(alumno);

        public List<Alumno> ObtenerLista() =>
            _alumnos;

    
        public Alumno? BuscarPorNombre(string nombre) =>
            _alumnos.FirstOrDefault(a => a.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase));

  
        public bool Eliminar(Alumno alumno) =>
            _alumnos.Remove(alumno);

  
        public void EliminarEnPosicion(int posicion)
        {
            if (posicion < 0 || posicion >= _alumnos.Count)
                throw new ArgumentOutOfRangeException(nameof(posicion), "La posición no existe en la lista.");

            _alumnos.RemoveAt(posicion);
        }
    }

