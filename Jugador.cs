using System;
namespace BankAccountNS
{
    public class Jugador
    {
        private string nombre;
        private int vida = 100;
        private double oro = 0;
        private bool npc = false;
        private int resistencia = 50;
        public Jugador(string nombre)
        {
            if (nombre == null) throw new ArgumentNullException();
            this.nombre = nombre;
        }
        public string GetNombre() => nombre;
        public double GetOro() => oro;
        public void anyadirOro(int c) => oro += c;
        public void quitarOro(int c)
        {
            if (c > oro) throw new ArgumentOutOfRangeException();
            oro -= c;
        }
    }
}
