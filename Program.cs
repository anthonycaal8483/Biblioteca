// EJEMPLO DE COMO CREAR UNA CLASE EN POO
using System;

// Clase que representa un libro
public class Libro
{
    // Atributos de la clase Libro
    public string Nombre { get; set; }
    public string Autor { get; set; }
    public int AnioEdicion { get; set; }

    // Constructor de la clase Libro
    public Libro(string nombre, string autor, int anioEdicion)
    {
        this.Nombre = nombre;
        this.Autor = autor;
        this.AnioEdicion = anioEdicion;
    }

    // Propiedades para acceder a los atributos
    public string nombre
    {
        get => Nombre;
        set => Nombre = value;
    }
    public string autor
    {
        get => Autor;
        set => Autor = value;
    }
    public int anioEdicion
    {
        get => AnioEdicion;
        set
        {
            if (value > 0 && value <= DateTime.Now.Year)
            {
                AnioEdicion = value;
            }
            else
            {
                throw new ArgumentException("El año de edición debe ser válido.");
            }
        }
    }

    // Método para mostrar información del libro
    public void MostrarInformacion()
    {
        Console.WriteLine($"Nombre: {Nombre}, Autor: {Autor}, Año de Edición: {AnioEdicion}");
    }

    // Método para evaluar si el libro tiene menos de un año de antigüedad
    public bool EsNuevo()
    {
        return (DateTime.Now.Year - AnioEdicion) < 1;
    }
}

// Código principal
public class Program
{
    public static void Main(string[] args)
    {
        var miLibro = new Libro("Cien Años de Soledad", "Gabriel García Márquez", DateTime.Now.Year);
        miLibro.MostrarInformacion();

        if (miLibro.EsNuevo())
        {
            Console.WriteLine("El libro es nuevo (menos de un año de antigüedad).");
        }
        else
        {
            Console.WriteLine("El libro NO es nuevo (tiene un año o más de antigüedad).");
        }
    }
}