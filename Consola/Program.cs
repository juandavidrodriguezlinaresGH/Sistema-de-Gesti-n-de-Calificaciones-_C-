using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Sistema_Calificaciones

{
    class Program
    {
        private static double[] calificaciones = new double[10];
        private static int cantidadIngresada = 0;
        private static readonly double NOTA_APROBACION = 3.0;

        static void Main(string[] args)
        {
            MostrarMenuPrincipal();
            
        }

        /**
         * Método recursivo que muestra el menú principal
         */
        private static void MostrarMenuPrincipal()
        {
            Console.WriteLine("\n===== SISTEMA DE GESTIÓN DE CALIFICACIONES =====");
            Console.WriteLine("1. Ingresar calificaciones");
            Console.WriteLine("2. Mostrar promedio");
            Console.WriteLine("3. Mostrar nota máxima y mínima");
            Console.WriteLine("4. Ver resumen de aprobados y reprobados");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");

            try
            {
                int opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        IngresarCalificaciones();
                        break;
                    case 2:
                        if (VerificarDatosIngresados())
                        {
                            double promedio = CalcularPromedio(calificaciones);
                            MostrarPromedio(promedio);
                        }
                        break;
                    case 3:
                        if (VerificarDatosIngresados())
                        {
                            double maxima = ObtenerNotaMaxima(calificaciones);
                            double minima = ObtenerNotaMinima(calificaciones);
                            MostrarNotasExtremas(maxima, minima);
                        }
                        break;
                    case 4:
                        if (VerificarDatosIngresados())
                        {
                            ContarAprobadosReprobados(calificaciones);
                        }
                        break;
                    case 5:
                        Console.WriteLine("Gracias por usar el sistema. ¡Hasta pronto!");
                        Environment.Exit(0);
                        break;
                    default:
                        Console.WriteLine("Opción inválida. Intente nuevamente.");
                        MostrarMenuPrincipal(); // Recursividad para opción inválida
                        break;
                        
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Entrada inválida. Debe ingresar un número.");
                
            }
            
            ContinuarPrograma();
            
        }
        
        /**
         * Método para preguntar si desea continuar
         */
        private static void ContinuarPrograma()
        {
            
            PreguntarContinuar("¿Desea realizar otra operación? (S/N): ");
           
        }
                  
        /**
         * Método recursivo para validar la respuesta S/N
         */
        private static void PreguntarContinuar(string mensaje)
        {
            Console.Write(mensaje);
            string respuesta = Console.ReadLine().ToUpper();

            if (respuesta == "S")
            {
                Console.Clear();
                MostrarMenuPrincipal();
                
            }
            else if (respuesta == "N")
            {
                Console.WriteLine("Gracias por usar el sistema. ¡Hasta pronto!");
                Environment.Exit(0);
            }
            else
            {
                Console.WriteLine("Respuesta inválida. Debe ingresar S o N.");
                PreguntarContinuar(mensaje); // Recursividad para respuesta inválida
            }
        }

        /**
         * Método para verificar que existan datos ingresados
         */
        private static bool VerificarDatosIngresados()
        {
            if (cantidadIngresada == 0)
            {
                Console.WriteLine("No hay calificaciones ingresadas. Por favor, ingrese calificaciones primero.");
                return false;
            }
            return true;
        }

        /**
         * Método void para ingresar calificaciones al arreglo
         */
        private static void IngresarCalificaciones()
        {
            if (cantidadIngresada >= calificaciones.Length)
            {
                Console.WriteLine("El arreglo ya está completo. No se pueden ingresar más calificaciones.");
                return;
            }

            Console.WriteLine("\n===== INGRESO DE CALIFICACIONES =====");
            Console.WriteLine("Calificaciones ingresadas: " + cantidadIngresada);
            Console.WriteLine("Calificaciones restantes: " + (calificaciones.Length - cantidadIngresada));

            IngresarCalificacion(cantidadIngresada);

            Console.WriteLine("Calificaciones ingresadas correctamente.");
        }

        /**
         * Método recursivo para ingresar una calificación en la posición indicada
         */
        private static void IngresarCalificacion(int posicion)
        {
            if (posicion >= calificaciones.Length)
            {
                Console.WriteLine("Se han ingresado todas las calificaciones.");
                return;
            }

            Console.Write("Ingrese calificación #" + (posicion + 1) + " (0.0 - 5.0): ");

            try
            {
                double nota = double.Parse(Console.ReadLine());

                if (nota >= 0.0 && nota <= 5.0)
                {
                    calificaciones[posicion] = nota;
                    cantidadIngresada++;

                    if (posicion + 1 < calificaciones.Length)
                    {
                        Console.Write("¿Desea ingresar otra calificación? (S/N): ");
                        string respuesta = Console.ReadLine().ToUpper();

                        if (respuesta == "S")
                        {
                            IngresarCalificacion(posicion + 1);
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Calificación fuera de rango. Debe estar entre 0.0 y 5.0.");
                    IngresarCalificacion(posicion); // Recursividad para nota fuera de rango
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Entrada inválida. Debe ingresar un número decimal.");
                IngresarCalificacion(posicion); // Recursividad para entrada inválida
            }
        }

        /**
         * Método con retorno para calcular el promedio de calificaciones
         */
        private static double CalcularPromedio(double[] calificaciones)
        {
            double suma = 0;

            for (int i = 0; i < cantidadIngresada; i++)
            {
                suma += calificaciones[i];
            }

            return suma / cantidadIngresada;
        }

        /**
         * Método void para mostrar el promedio
         */
        private static void MostrarPromedio(double promedio)
        {
            Console.WriteLine("\n===== PROMEDIO DE CALIFICACIONES =====");
            Console.WriteLine("El promedio de las calificaciones es: " + promedio.ToString("F2"));

            if (promedio >= NOTA_APROBACION)
            {
                Console.WriteLine("El promedio indica APROBACIÓN.");
            }
            else
            {
                Console.WriteLine("El promedio indica REPROBACIÓN.");
            }
        }

        /**
         * Método con retorno para obtener la nota máxima
         */
        private static double ObtenerNotaMaxima(double[] calificaciones)
        {
            double maxima = calificaciones[0];

            for (int i = 1; i < cantidadIngresada; i++)
            {
                if (calificaciones[i] > maxima)
                {
                    maxima = calificaciones[i];
                }
            }

            return maxima;
        }

        /**
         * Método con retorno para obtener la nota mínima
         */
        private static double ObtenerNotaMinima(double[] calificaciones)
        {
            double minima = calificaciones[0];

            for (int i = 1; i < cantidadIngresada; i++)
            {
                if (calificaciones[i] < minima)
                {
                    minima = calificaciones[i];
                }
            }

            return minima;
        }

        /**
         * Método void para mostrar las notas extremas
         */
        private static void MostrarNotasExtremas(double maxima, double minima)
        {
            Console.WriteLine("\n===== NOTAS EXTREMAS =====");
            Console.WriteLine("La nota más alta es: " + maxima.ToString("F2"));
            Console.WriteLine("La nota más baja es: " + minima.ToString("F2"));
        }

        /**
         * Método void para contar aprobados y reprobados
         */
        private static void ContarAprobadosReprobados(double[] calificaciones)
        {
            int aprobados = 0;
            int reprobados = 0;

            for (int i = 0; i < cantidadIngresada; i++)
            {
                if (calificaciones[i] >= NOTA_APROBACION)
                {
                    aprobados++;
                }
                else
                {
                    reprobados++;
                }
            }

            Console.WriteLine("\n===== RESUMEN DE APROBADOS Y REPROBADOS =====");
            Console.WriteLine("Total de calificaciones: " + cantidadIngresada);
            Console.WriteLine("Calificaciones aprobadas: " + aprobados);
            Console.WriteLine("Calificaciones reprobadas: " + reprobados);
            Console.WriteLine("Porcentaje de aprobación: " + ((double)aprobados / cantidadIngresada * 100).ToString("F2") + "%");
        }
    }
}

