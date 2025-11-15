using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace arbol
{
    internal class Nodo
    {
        public int Nombre;
        public List<Nodo> EstadoSig = new List<Nodo>();
        
        public Nodo() { }
        public void AgregarEstado(Nodo estado)
        {
            EstadoSig.Add(estado);
        }

        public Nodo BuscarEstado(Nodo estado, int nombre)
        {
            Nodo resultado = null;
            foreach (Nodo hijo in estado.EstadoSig)
            {
                if (hijo.Nombre == nombre)
                {
                    resultado = hijo;
                    break;
                }
                else
                {
                    resultado = BuscarEstado(hijo, nombre);
                    if (resultado != null)
                    {
                        break;
                    }
                }
            }
            return resultado;
        }

        public Nodo BusquedaCapa(Nodo estado, int nombreBusqueda)
        {
            Nodo resultado = null;
            Queue<Nodo> cola = new Queue<Nodo>();
            cola.Enqueue(estado);
            while (cola.Count > 0)
            {
                Nodo nodoActual = cola.Dequeue();
                if (nodoActual.Nombre == nombreBusqueda)
                {
                    resultado = nodoActual;
                    break;
                }
                foreach (Nodo hijo in nodoActual.EstadoSig)
                {
                    cola.Enqueue(hijo);
                }
            }
            return resultado;

        }
    }
}
