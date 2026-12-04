using System;
using System.Diagnostics;
using System.Text;
using ListaEnlazada.Logica;

Console.OutputEncoding = Encoding.UTF8;

MiListaEnlazada lista = new MiListaEnlazada();
int opcion;

do
{
    Console.WriteLine($"\n===== LISTA ENLAZADA ({lista.Cantidad} elementos) =====");
    Console.WriteLine("1. Agregar");
    Console.WriteLine("2. Insertar");
    Console.WriteLine("3. Eliminar");
    Console.WriteLine("4. Cambiar");
    Console.WriteLine("5. Mostrar Lista");
    Console.WriteLine("6. Llenar Aleatoriamente");
    Console.WriteLine("7. Obtener Pares");
    Console.WriteLine("8. Obtener Primos");
    Console.WriteLine("9. Búsqueda Secuencial");
    Console.WriteLine("10. Búsqueda Mejorada");
    Console.WriteLine("11. Buscar Todos");
    Console.WriteLine("12. Ordenamiento Burbuja");
    Console.WriteLine("13. Ordenamiento Selección");
    Console.WriteLine("14. Ordenamiento Inserción");
    Console.WriteLine("15. Salir");

    opcion = LeerEntero("Elige una opción: ");

    if (lista.EstaVacia && opcion != 1 && opcion != 2 && opcion != 6 && opcion >= 1 && opcion <= 14)
    {
        Console.WriteLine("La lista está vacía.");
        continue;
    }

    switch (opcion)
    {
        case 1:
            {
                int valor = LeerEntero("Valor: ");
                Medir(() => lista.Agregar(valor));
                break;
            }
        case 2:
            {
                int posicion = LeerRango("Posición: ", 0, lista.Cantidad);
                int valor = LeerEntero("Valor: ");
                Medir(() => lista.Insertar(posicion, valor));
                break;
            }
        case 3:
            {
                int tipo = LeerRango("1) Por posición  2) Por valor: ", 1, 2);

                if (tipo == 1)
                {
                    int posicion = LeerRango("Posición: ", 0, lista.Cantidad - 1);
                    Medir(() => lista.EliminarEnPosicion(posicion));
                }
                else
                {
                    int valor = LeerEntero("Valor: ");
                    bool eliminado = false;
                    Medir(() => eliminado = lista.Eliminar(valor));
                    Console.WriteLine(eliminado ? "Elemento eliminado." : "Valor no encontrado.");
                }
                break;
            }
        case 4:
            {
                int posicion = LeerRango("Posición: ", 0, lista.Cantidad - 1);
                int valor = LeerEntero("Nuevo valor: ");
                Medir(() => lista.Cambiar(posicion, valor));
                break;
            }
        case 5:
            {
                string texto = "";
                Medir(() => texto = lista.ToString());
                Console.WriteLine(texto);
                break;
            }
        case 6:
            {
                int cantidad = LeerRango("Cantidad de registros: ", 1, 2000000);
                Medir(() => lista.Llenar(cantidad, 1, 1000000));
                break;
            }
        case 7:
            {
                MiListaEnlazada pares = new MiListaEnlazada();
                Medir(() => pares = lista.ObtenerPares());
                Mostrar(pares);
                break;
            }
        case 8:
            {
                MiListaEnlazada primos = new MiListaEnlazada();
                Medir(() => primos = lista.ObtenerPrimos());
                Mostrar(primos);
                break;
            }
        case 9:
            {
                int valor = LeerEntero("Valor a buscar: ");
                int posicion = -1;
                Medir(() => posicion = lista.BusquedaSecuencial(valor));
                Console.WriteLine(posicion == -1 ? "No encontrado." : $"Posición: {posicion}");
                break;
            }
        case 10:
            {
                int valor = LeerEntero("Valor a buscar: ");
                int posicion = -1;
                int comparaciones = 0;
                Medir(() => posicion = lista.BusquedaSecuencialMejorada(valor, out comparaciones));
                Console.WriteLine(posicion == -1 ? "No encontrado." : $"Posición: {posicion}");
                Console.WriteLine($"Comparaciones: {comparaciones}");
                break;
            }
        case 11:
            {
                int valor = LeerEntero("Valor a buscar: ");
                MiListaEnlazada posiciones = new MiListaEnlazada();
                Medir(() => posiciones = lista.BuscarTodos(valor));

                if (posiciones.EstaVacia)
                    Console.WriteLine("No encontrado.");
                else
                    Mostrar(posiciones);
                break;
            }
        case 12:
            Ordenar(lista.OrdenamientoBurbuja);
            break;
        case 13:
            Ordenar(lista.OrdenamientoSeleccion);
            break;
        case 14:
            Ordenar(lista.OrdenamientoInsercion);
            break;
        case 15:
            Console.WriteLine("Fin del programa.");
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
} while (opcion != 15);

int LeerEntero(string mensaje)
{
    int numero;
    Console.Write(mensaje);

    while (!int.TryParse(Console.ReadLine(), out numero))
        Console.Write("Escribe un número entero: ");

    return numero;
}

int LeerRango(string mensaje, int minimo, int maximo)
{
    int numero = LeerEntero(mensaje);

    while (numero < minimo || numero > maximo)
        numero = LeerEntero($"Debe estar entre {minimo} y {maximo}: ");

    return numero;
}

void Medir(Action proceso)
{
    Stopwatch cronometro = Stopwatch.StartNew();
    proceso();
    cronometro.Stop();

    Console.WriteLine("\n--- Tiempo de ejecución ---");
    Console.WriteLine(MiListaEnlazada.FormatearTiempo(cronometro));
}

void Mostrar(MiListaEnlazada resultado)
{
    Console.WriteLine($"Total: {resultado.Cantidad}");

    if (resultado.Cantidad <= 100 || LeerRango("¿Mostrar todos? 1) Sí  2) No: ", 1, 2) == 1)
        Console.WriteLine(resultado);
}

void Ordenar(Action metodo)
{
    Console.WriteLine("Ordenando espera");
    Medir(metodo);
    Mostrar(lista);
}