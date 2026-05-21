using biblio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sem_09_Pact_2026
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcio = 0;
            Arbol abb = new Arbol();
            do
            {
                Console.Clear();
                Console.WriteLine("1. insertar numeros");
                Console.WriteLine("2. suma de orden");
                Console.WriteLine("3. hojas");
                Console.WriteLine("4. ramas");
                Console.WriteLine("5. niveles");
                Console.WriteLine("0. Salir");
                Console.Write("Ingrese una opcion: ");
                opcio = int.Parse(Console.ReadLine());
                switch (opcio)
                {
                    case 1:
                        Console.WriteLine("ingresar numeros para el arbol:");
                        int num = int.Parse(Console.ReadLine());
                        abb.insertar(ref abb.raiz_principal, num);
                        break;
                    case 2:
                        Console.WriteLine("En orden: ");
                        int suma = abb.sumaroden(abb.raiz_principal);
                        Console.WriteLine("Suma total: " + suma);
                        break;
                    case 3:
                        Console.WriteLine("Hojas: ");
                        int hojas = abb.Contarhoja(abb.raiz_principal);
                        Console.WriteLine("Total de hojas: " + hojas);
                        break;
                    case 4:
                        int ramas = abb.Contarhoja(abb.raiz_principal);
                        Console.WriteLine("total de ramas: " + ramas);
                        break;
                    case 5:
                        int niveles = abb.contarniveles(abb.raiz_principal);
                        Console.WriteLine("Total de niveles;" + niveles);
                        break;
                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }
                if (opcio != 0)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcio != 6);
        }
    }
}
