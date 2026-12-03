using System;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        // Campos
        private Nodo? _inicio;
        private Nodo? _fin;
        private int _cantidad;

        // Propiedades
        public bool EstaVacia => _inicio == null;
        public int Cantidad => _cantidad;

     
        public void Agregar(int valor)
        {
            Nodo nuevo = new Nodo(valor);

            if (EstaVacia)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin!.Siguiente = nuevo;
                _fin = nuevo;
            }

            _cantidad++;
        }

        // 2. Insertar en una posición
        public void Insertar(int posicion, int valor)
        {
            if (posicion < 0 || posicion > _cantidad)
                throw new ArgumentOutOfRangeException(nameof(posicion));

            if (posicion == _cantidad)
            {
                Agregar(valor);
                return;
            }

            Nodo nuevo = new Nodo(valor);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo anterior = ObtenerNodo(posicion - 1);
                nuevo.Siguiente = anterior.Siguiente;
                anterior.Siguiente = nuevo;
            }

            _cantidad++;
        }

        public bool Eliminar(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    EliminarEnPosicion(posicion);
                    return true;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            return false;
        }

        // 3. Eliminar por posición
        public void EliminarEnPosicion(int posicion)
        {
            if (posicion < 0 || posicion >= _cantidad)
                throw new ArgumentOutOfRangeException(nameof(posicion));

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;

                if (_inicio == null)
                    _fin = null;
            }
            else
            {
                Nodo anterior = ObtenerNodo(posicion - 1);
                anterior.Siguiente = anterior.Siguiente!.Siguiente;

                if (anterior.Siguiente == null)
                    _fin = anterior;
            }

            _cantidad--;
        }

        // 4. Cambiar el valor de una posición
        public void Cambiar(int posicion, int nuevoValor)
        {
            if (posicion < 0 || posicion >= _cantidad)
                throw new ArgumentOutOfRangeException(nameof(posicion));

            ObtenerNodo(posicion).Dato = nuevoValor;
        }

        // 5. Llenar con valores aleatorios (reemplaza el contenido)
        public void Llenar(int cantidad, int minimo, int maximo)
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;

            Random random = new Random();

            for (int i = 0; i < cantidad; i++)
                Agregar(random.Next(minimo, maximo + 1));
        }

        // 6. Mostrar el contenido
        public override string ToString()
        {
            if (EstaVacia)
                return "La lista está vacía.";

            StringBuilder texto = new StringBuilder();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                texto.Append(actual.Dato);

                if (actual.Siguiente != null)
                    texto.Append(" → ");

                actual = actual.Siguiente;
            }

            return texto.ToString();
        }

        private Nodo ObtenerNodo(int posicion)
        {
            Nodo actual = _inicio!;

            for (int i = 0; i < posicion; i++)
                actual = actual.Siguiente!;

            return actual;
        }
    }
}