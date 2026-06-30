using System;
using System.Collections.Generic;

namespace MaquinaCafe
{
    public class Bebida
    {
        public string Nombre { get; set; }
        public int Precio { get; set; }
        public int Stock { get; set; }

        public Bebida(string nombre, int precio, int stock)
        {
            Nombre = nombre;
            Precio = precio;
            Stock = stock;
        }
    }

    public class CafeMachine
    {
        private readonly Dictionary<string, Bebida> _menu;

        public int Saldo { get; private set; }

        public CafeMachine()
        {
            _menu = new Dictionary<string, Bebida>()
            {
                { "Cafe", new Bebida("Cafe",100,10) },
                { "Te", new Bebida("Te",75,10) },
                { "Agua", new Bebida("Agua",50,10) }
            };
        }

        public void InsertarMoneda(int monto)
        {
            Saldo += monto;
        }

        public bool SeleccionarBebida(string bebida)
        {
            if (!_menu.ContainsKey(bebida))
                throw new ArgumentException("La bebida no existe.");

            var item = _menu[bebida];

            if (item.Stock <= 0)
                return false;

            if (Saldo < item.Precio)
                return false;

            Saldo -= item.Precio;
            item.Stock--;

            return true;
        }

        public int ObtenerCambio()
        {
            int cambio = Saldo;
            Saldo = 0;
            return cambio;
        }

        public void DevolverMonedas()
        {
            Saldo = 0;
        }

        public Dictionary<string, int> ObtenerMenu()
        {
            return new Dictionary<string, int>()
            {
                { "Cafe", 100 },
                { "Te", 75 },
                { "Agua", 50 }
            };
        }

        public void AgotarStock(string bebida)
        {
            if (_menu.ContainsKey(bebida))
                _menu[bebida].Stock = 0;
        }
    }
}