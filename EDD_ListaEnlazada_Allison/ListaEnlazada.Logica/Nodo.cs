namespace ListaEnlazada.Logica
{
    public class Nodo
    {
        //Constructor
        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }

        //Propiedades
        public int Dato { get; set; }
        public Nodo? Siguiente { get; set; }
    }
}