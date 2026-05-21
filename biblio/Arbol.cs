using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace biblio
{
    public class Arbol
    {
        public Nodo raiz_principal = null;
        public void insertar(ref Nodo raiz, int numero)
        {
            if (raiz == null)
            {
                Nodo nuevo = new Nodo();
                nuevo.dato = numero;
                nuevo.izq = null;
                nuevo.der = null;
                raiz = nuevo;
            }
            else if (numero < raiz.dato)
            {
                insertar(ref raiz.izq, numero);
            }
            else if (numero > raiz.dato)
            {
                insertar(ref raiz.der, numero);
            }

        }
        public int sumaroden(Nodo raiz)
        {
            if (raiz == null) return 0;
            int izqui = sumaroden(raiz.izq);
            Console.WriteLine(raiz.dato + " ");
            int dere = sumaroden(raiz.der);
            return izqui + raiz.dato + dere;
        }
        public int Contarhoja(Nodo raiz)
        {
            if (raiz == null) return 0;
            if (raiz.izq == null && raiz.der == null)
            {
                Console.WriteLine(raiz.dato + " ");
                return 1;
            }

            return Contarhoja(raiz.izq) + Contarhoja(raiz.der);
        }
        public int contarniveles (Nodo raiz)
        {
            if ( raiz == null ) return 0;
            int nivelizq = contarniveles(raiz.izq);
            int nivelder = contarniveles(raiz.der);
            if (nivelizq > nivelder) return nivelizq + 1;
            else return nivelder + 1;
        }
        public int ContarRamas(Nodo raiz)
        {
            if (raiz == null) return 0;
            int esRama = (raiz.izq != null || raiz.der != null) ? 1 : 0;
            return esRama + ContarRamas(raiz.izq) + ContarRamas(raiz.der);
        }
    }
}
