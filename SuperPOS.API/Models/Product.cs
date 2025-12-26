using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SuperPOS.API.Models
{
    // AHORA: Product implementa INotifyPropertyChanged para avisar cambios
    public class Product : INotifyPropertyChanged
    {
        // CAMPOS PRIVADOS (Backing Fields)
        private int _stock;
        private string _name;
        private decimal _price;

        public int Id { get; set; } // El ID generalmente no cambia en la UI, puede quedar simple.

        public string Name
        {
            get { return _name; }
            set
            {
                if (_name != value)
                {
                    _name = value;
                    OnPropertyChanged(); // <--- ¡Avisamos que cambió el Nombre!
                }
            }
        }

        public decimal Price
        {
            get { return _price; }
            set
            {
                if (_price != value)
                {
                    _price = value;
                    OnPropertyChanged();
                }
            }
        }

        // AQUÍ ESTÁ LA CLAVE DE TU PROBLEMA
        public int Stock
        {
            get { return _stock; }
            set
            {
                if (_stock != value)
                {
                    _stock = value;
                    // 1. Avisamos que cambió el Stock
                    OnPropertyChanged();

                    // 2. ¡TRUCO DE ARQUITECTO! 🧠
                    // Como 'IsLowStock' depende del Stock, avisamos que ELLA TAMBIÉN cambió.
                    // Si no haces esto, el CheckBox no se enterará.
                    OnPropertyChanged(nameof(IsLowStock));
                }
            }
        }

        public bool IsLowStock
        {
            get { return Stock < 5; }
        }

        // --- Implementación de la Interfaz (Igual que en ViewModelBase) ---
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}