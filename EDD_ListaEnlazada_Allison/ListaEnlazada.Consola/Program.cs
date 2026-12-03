using System;
using System.Diagnostics;
using System.Text;
using ListaEnlazada.Logica;

Console.OutputEncoding = Encoding.UTF8;

//  Operaciones
MiListaEnlazada lista = new MiListaEnlazada();

lista.Agregar(10);
lista.Agregar(20);
lista.Agregar(30);
Console.WriteLine(lista);

lista.Insertar(1, 15);
Console.WriteLine(lista);

lista.Cambiar(2, 25);
Console.WriteLine(lista);

lista.Eliminar(15);
Console.WriteLine(lista);

lista.EliminarEnPosicion(0);
Console.WriteLine(lista);

lista.Llenar(10, 1, 100);
Console.WriteLine(lista);

Console.WriteLine("\n--- Análisis numérico ---");

MiListaEnlazada numeros = new MiListaEnlazada();

for (int i = 1; i <= 12; i++)
    numeros.Agregar(i);

Console.WriteLine($"Lista:  {numeros}");
Console.WriteLine($"Pares:  {numeros.ObtenerPares()}");
Console.WriteLine($"Primos: {numeros.ObtenerPrimos()}");

// --- Búsquedas ---
Console.WriteLine("\n--- Búsquedas ---");

MiListaEnlazada busqueda = new MiListaEnlazada();
busqueda.Agregar(10);
busqueda.Agregar(20);
busqueda.Agregar(10);
busqueda.Agregar(30);
busqueda.Agregar(10);

Console.WriteLine($"Lista: {busqueda}");
Console.WriteLine($"Posiciones del 10: {busqueda.BuscarTodos(10)}");

//  Prueba 
Console.WriteLine("\n--- Prueba con 600,001 registros ---");

MiListaEnlazada grande = new MiListaEnlazada();
grande.Llenar(600000, 1, 1000000);
grande.Agregar(-1); 

Stopwatch cronometro = Stopwatch.StartNew();
int posicion = grande.BusquedaSecuencial(-1);
cronometro.Stop();
Console.WriteLine($"\nSecuencial - Posición: {posicion}");
Console.WriteLine(MiListaEnlazada.FormatearTiempo(cronometro));

cronometro.Restart();
posicion = grande.BusquedaSecuencialMejorada(-1, out int comparaciones);
cronometro.Stop();
Console.WriteLine($"\nMejorada - Posición: {posicion}");
Console.WriteLine($"Comparaciones: {comparaciones}");
Console.WriteLine(MiListaEnlazada.FormatearTiempo(cronometro));

cronometro.Restart();
MiListaEnlazada encontrados = grande.BuscarTodos(-1);
cronometro.Stop();
Console.WriteLine($"\nBuscar todos - Posiciones: {encontrados}");
Console.WriteLine(MiListaEnlazada.FormatearTiempo(cronometro));

int noExiste = grande.BusquedaSecuencial(-5);
Console.WriteLine(noExiste == -1 ? "\nValor -5 no encontrado." : $"\nPosición: {noExiste}");