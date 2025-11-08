using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana12_ejercicio
{
    internal class libreria
    {
        private string[] nombres = new string[0];
        private decimal[] precios = new decimal[0];
        public void Registrar()
        {
            Console.Write("Ingrese el nombre del libro: ");
            string nombre = Console.ReadLine();

            if (nombre == "" || nombre == " ")
            {
                Console.WriteLine("El nombre no puede estar vacío.\n");
                return;
            }           
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    Console.WriteLine("Ya existe un libro con ese nombre.\n");
                    return;
                }
            }
            Console.Write("Ingrese el precio del libro: ");
            string entradaPrecio = Console.ReadLine();
            decimal precio;
            bool esNumero = decimal.TryParse(entradaPrecio, out precio);

            if (!esNumero)
            {
                Console.WriteLine("El precio debe ser un número.\n");
                return;
            }
            if (precio < 0 || precio > 1000)
            {
                Console.WriteLine("El precio debe ser positivo y menor o igual a 1000.\n");
                return;
            }
            Array.Resize(ref nombres, nombres.Length + 1);
            Array.Resize(ref precios, precios.Length + 1);

            nombres[nombres.Length - 1] = nombre;
            precios[precios.Length - 1] = precio;

            Console.WriteLine("Libro registrado correctamente.\n");
        }
        public void Mostrar()
        {
            if (nombres.Length == 0)
            {
                Console.WriteLine("No hay libros registrados.\n");
                return;
            }

            Console.WriteLine("\n--- LISTA DE LIBROS ---");
            for (int i = 0; i < nombres.Length; i++)
            {
                Console.WriteLine((i + 1) + ". " + nombres[i] + " - S/ " + precios[i].ToString("0.00"));
            }
            Console.WriteLine();
        }
        public void Modificar()
        {
            Console.Write("Ingrese el nombre del libro a modificar: ");
            string nombre = Console.ReadLine();

            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    indice = i;
                    break;
                }
            }

            if (indice == -1)
            {
                Console.WriteLine("Libro no encontrado.\n");
                return;
            }

            Console.Write("Ingrese el nuevo nombre: ");
            string nuevoNombre = Console.ReadLine();

            if (nuevoNombre == "" || nuevoNombre == " ")
            {
                Console.WriteLine("El nombre no puede estar vacío.\n");
                return;
            }

            for (int i = 0; i < nombres.Length; i++)
            {
                if (i != indice && nombres[i].ToLower() == nuevoNombre.ToLower())
                {
                    Console.WriteLine("Ya existe otro libro con ese nombre.\n");
                    return;
                }
            }

            Console.Write("Ingrese el nuevo precio: ");
            string entradaPrecio = Console.ReadLine();

            decimal nuevoPrecio;
            bool esNumero = decimal.TryParse(entradaPrecio, out nuevoPrecio);

            if (!esNumero)
            {
                Console.WriteLine("El precio debe ser un número.\n");
                return;
            }

            if (nuevoPrecio < 0 || nuevoPrecio > 1000)
            {
                Console.WriteLine("El precio debe ser positivo y menor o igual a 1000.\n");
                return;
            }

            nombres[indice] = nuevoNombre;
            precios[indice] = nuevoPrecio;

            Console.WriteLine("Libro modificado correctamente.\n");
        }
        public void Eliminar()
        {
            Console.Write("Ingrese el nombre del libro a eliminar: ");
            string nombre = Console.ReadLine();

            int indice = -1;
            for (int i = 0; i < nombres.Length; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                {
                    indice = i;
                    break;
                }
            }
            if (indice == -1)
            {
                Console.WriteLine("Libro no encontrado.\n");
                return;
            }

            for (int i = indice; i < nombres.Length - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            Array.Resize(ref nombres, nombres.Length - 1);
            Array.Resize(ref precios, precios.Length - 1);

            Console.WriteLine("Libro eliminado correctamente.\n");
        }
    }  
}
