using System;
using System.Diagnostics;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        private Nodo? _inicio;
        private Nodo? _fin;
        private int _cantidad;

        public bool EstaVacia => _inicio == null;
        public int Cantidad => _cantidad;

        // 1. Agregar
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

        // 2. Insertar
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

        // 3. Eliminar por valor
        public bool Eliminar(int valor)
        {
            int posicion = BusquedaSecuencial(valor);

            if (posicion == -1)
                return false;

            EliminarEnPosicion(posicion);
            return true;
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

        // 4. Cambiar
        public void Cambiar(int posicion, int nuevoValor)
        {
            if (posicion < 0 || posicion >= _cantidad)
                throw new ArgumentOutOfRangeException(nameof(posicion));

            ObtenerNodo(posicion).Dato = nuevoValor;
        }

        // 5. Llenar
        public void Llenar(int cantidad, int minimo, int maximo)
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;

            Random random = new Random();

            for (int i = 0; i < cantidad; i++)
                Agregar(random.Next(minimo, maximo + 1));
        }

        // 6. ToString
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

        // 7. EsPar
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // 8. EsPrimo
        public bool EsPrimo(int numero)
        {
            if (numero < 2)
                return false;

            if (numero == 2)
                return true;

            if (EsPar(numero))
                return false;

            for (int divisor = 3; divisor <= numero / divisor; divisor += 2)
            {
                if (numero % divisor == 0)
                    return false;
            }

            return true;
        }

        // 9. ObtenerPares
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    pares.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }

            return pares;
        }

        // 10. ObtenerPrimos
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    primos.Agregar(actual.Dato);

                actual = actual.Siguiente;
            }

            return primos;
        }

        // 11. Búsqueda secuencial
        public int BusquedaSecuencial(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // 12. Búsqueda secuencial mejorada
        public int BusquedaSecuencialMejorada(int valor, out int comparaciones)
        {
            Nodo? actual = _inicio;
            int posicion = 0;
            comparaciones = 0;

            while (actual != null)
            {
                comparaciones++;

                if (actual.Dato == valor)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }

            return -1;
        }

        // 13. Buscar todos
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);

                actual = actual.Siguiente;
                posicion++;
            }

            return posiciones;
        }
        //  Burbuja
        public void OrdenamientoBurbuja()
        {
            if (_cantidad < 2)
                return;

            Nodo? limite = null;
            bool huboCambio;

            do
            {
                huboCambio = false;
                Nodo actual = _inicio!;

                while (actual.Siguiente != limite)
                {
                    if (actual.Dato > actual.Siguiente!.Dato)
                    {
                        Intercambiar(actual, actual.Siguiente);
                        huboCambio = true;
                    }

                    actual = actual.Siguiente;
                }

                limite = actual;
            } while (huboCambio);
        }

        // 15. Selección
        public void OrdenamientoSeleccion()
        {
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo minimo = actual;
                Nodo? revisar = actual.Siguiente;

                while (revisar != null)
                {
                    if (revisar.Dato < minimo.Dato)
                        minimo = revisar;

                    revisar = revisar.Siguiente;
                }

                if (minimo != actual)
                    Intercambiar(actual, minimo);

                actual = actual.Siguiente;
            }
        }

        // 16. Inserción
        public void OrdenamientoInsercion()
        {
            Nodo? ordenada = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo? siguiente = actual.Siguiente;

                if (ordenada == null || actual.Dato <= ordenada.Dato)
                {
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    Nodo anterior = ordenada;

                    while (anterior.Siguiente != null && anterior.Siguiente.Dato < actual.Dato)
                        anterior = anterior.Siguiente;

                    actual.Siguiente = anterior.Siguiente;
                    anterior.Siguiente = actual;
                }

                actual = siguiente;
            }

            _inicio = ordenada;
            _fin = _inicio;

            while (_fin?.Siguiente != null)
                _fin = _fin.Siguiente;
        }

        private void Intercambiar(Nodo a, Nodo b)
        {
            int temporal = a.Dato;
            a.Dato = b.Dato;
            b.Dato = temporal;
        }

        // Medición de tiempo
        public static string FormatearTiempo(Stopwatch cronometro)
        {
            TimeSpan tiempo = cronometro.Elapsed;
            long nanosegundos = tiempo.Ticks * 100;

            return $"Minutos:      {tiempo.TotalMinutes:F8}\n" +
                   $"Segundos:     {tiempo.TotalSeconds:F7}\n" +
                   $"Milisegundos: {tiempo.TotalMilliseconds:F4}\n" +
                   $"Nanosegundos: {nanosegundos:N0}";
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