using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace semana12_ejercicio
{
    internal class Program
    {
        static void Main(string[] args)
        {
            libreria libreria = new libreria();
            string[] opciones = {
                "Registrar libro",
                "Mostrar libros",
                "Modificar libro",
                "Eliminar libro",
                "Salir"
            };
            int indiceSeleccionado = 0;
            ConsoleKeyInfo tecla;
            do
            {
                MostrarMenu(opciones, indiceSeleccionado);
                tecla = Console.ReadKey(true);

                switch (tecla.Key)
                {
                    case ConsoleKey.UpArrow:
                        indiceSeleccionado--;
                        if (indiceSeleccionado < 0) indiceSeleccionado = opciones.Length - 1;
                        break;

                    case ConsoleKey.DownArrow:
                        indiceSeleccionado++;
                        if (indiceSeleccionado >= opciones.Length) indiceSeleccionado = 0;
                        break;

                    case ConsoleKey.Enter:
                        Console.Clear();
                        switch (indiceSeleccionado)
                        {
                            case 0:
                                libreria.Registrar();
                                break;
                            case 1:
                                libreria.Mostrar();
                                break;
                            case 2:
                                libreria.Modificar();
                                break;
                            case 3:
                                libreria.Eliminar();
                                break;
                            case 4:
                                Console.WriteLine("Saliendo del programa ");
                                return;
                        }
                        Console.WriteLine("\nPresione cualquier tecla para volver al menú ");
                        Console.ReadKey(true);
                        break;
                }

            } while (tecla.Key != ConsoleKey.Escape);
        }

        static void MostrarMenu(string[] opciones, int indiceSeleccionado)
        {
            Console.Clear();
            Console.WriteLine("===== MENÚ LIBRERÍA =====\n");

            for (int i = 0; i < opciones.Length; i++)
            {
                if (i == indiceSeleccionado)
                {
                    Console.ForegroundColor = ConsoleColor.Black;
                    Console.BackgroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"----> {opciones[i]}");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"  {opciones[i]}");
                }
            }

            Console.WriteLine("\nUse las flechas para moverse, Enter para seleccionar.");

        }
    }
}
