using ListaEnlazada.Logica;

Nodo primero = new Nodo(10);
Nodo segundo = new Nodo(20);
primero.Siguiente = segundo;

Console.WriteLine(primero.Dato);
Console.WriteLine(primero.Siguiente.Dato);