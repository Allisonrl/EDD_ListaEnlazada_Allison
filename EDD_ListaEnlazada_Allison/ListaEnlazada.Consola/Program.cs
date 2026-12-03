using System;
using System.Text;
using ListaEnlazada.Logica;

Console.OutputEncoding = Encoding.UTF8;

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