using Dsw2026Ej11.Domain;
using System;
namespace Dsw2026Ej11.Collections;

/*
 * Para cada punto crear un método que permita:
 * 1. Obtener el primer libro (GetPrimero)
 * 2. Obtener el último libro (GetUltimo)
 * 3. Obtener la suma de precios (GetTotalPrecios)
 * 4. Obtener el promedio de precios (GetPromedioPrecios)
 * 5. Obtener la lista de libros con Id mayor a 15 (GetListById)
 * 6. Obtener una lista de cada libro con su título y precio en formato moneda (GetLibros) (debe retornar una lista de string)
 * 7. Obtener el libro con el precio más alto (GetMayorPrecio)
 * 8. Obtener el libro con el precio más bajo (GetMenorPrecio)
 * 9. Obtener los libros cuyo precio sea mayor al promedio (GetMayorPromedio)
 * 10. Obtener los libros ordenados por título de forma descendente
 * En todos los casos debe aplicarse LINQ
 */
public class CasoLinq
{
    private List<Libro> libros = Libro.CrearLista();

    // Desarrollo del 1. Obtener el primer libro (GetPrimero)
    public Libro GetPrimero()
    {
        return libros.First();
    }

    // Desarrollo del 2. Obtener el último libro (GetUltimo)
    public Libro GetUltimo()
    {
        return libros.Last();
    }

    // Desarrollo del 3. Obtener la suma de precios (GetTotalPrecios)
    public decimal GetTotalPrecios()
    {
        return libros.Sum(libro => libro.Precio);
    }

    // Desarrollo del 4. Obtener el promedio de precios (GetPromedioPrecios)
    public decimal GetPromedioPrecios()
    {
        return libros.Average(libro => libro.Precio);
    }

    // Desarrollo del 5. Obtener la lista de libros con Id mayor a 15 (GetListById)
    public IEnumerable<Libro> GetListById()
    {
        return libros.Where(libro => libro.Id > 15);
    }

    // Desarrollo del 6. Obtener una lista de cada libro con su título y precio en formato moneda (GetLibros) (debe retornar una lista de string)
    public List<string> GetLibros()
    {
        return libros.Select(libro => $"{libro.Titulo}: {libro.Precio:C}").ToList();
    }

    // Desarrollo del 7. Obtener el libro con el precio más alto (GetMayorPrecio)
    public Libro GetMayorPrecio()
    {
        return libros.MaxBy(libro => libro.Precio)!;
    }

    // Desarrollo del 8. Obtener el libro con el precio más bajo (GetMenorPrecio)
    public Libro GetMenorPrecio()
    {
        return libros.MinBy(libro => libro.Precio)!;
    }

    // Desarrollo del 9. Obtener los libros cuyo precio sea mayor al promedio (GetMayorPromedio)
    public IEnumerable<Libro> GetMayorPromedio()
    {
        decimal promedio = GetPromedioPrecios();
        return libros.Where(libro => libro.Precio > promedio);
    }

    // Desarrollo del 10. Obtener los libros ordenados por título de forma descendente
    public IEnumerable<Libro> GetLibrosOrdenados()
    {
        return libros.OrderByDescending(libro => libro.Titulo);
    }
}
