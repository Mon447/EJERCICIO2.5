using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO2._5
{
    public class Nodo
    {
        public int Dato { get; set; }
        public Nodo Siguiente { get; set; } 

        public Nodo(int valor)
        {
            Dato = valor;
            Siguiente = null;
        }
    }
    public class Pila
    {
        private Nodo Cima; 

        public Pila()
        {
            Cima = null;
        }
        public bool EstaVacia()
        {
            return Cima == null;
        }
        public void Push(int valor)
        {
            Nodo nuevoNodo = new Nodo(valor);

            nuevoNodo.Siguiente = Cima;
            Cima = nuevoNodo;
        }
        public int Peek()
        {
            if (Cima == null)
            {
                throw new InvalidOperationException("LA PILA ESTA VACIA");
            }
            return Cima.Dato;
        }
        public int Pop()
        {
            if (Cima == null)
            {
                throw new InvalidOperationException("NO SE PUEDE EXTRAER");
            }

            int valorExtraido = Cima.Dato;
            Cima = Cima.Siguiente; 

            return valorExtraido;
        }
    }
}
