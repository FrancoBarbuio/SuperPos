using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SuperPOS.ViewModels
{
    // Implementamos INotifyPropertyChanged. 
    // Esta es la interfaz "mensajera" de WPF.
    public class ViewModelBase : INotifyPropertyChanged
    {
        // El evento que se dispara cuando algo cambia.
        public event PropertyChangedEventHandler? PropertyChanged;

        // Este método se encarga de avisar a la interfaz gráfica.
        // [CallerMemberName] es un truco de C#: permite llamar a OnPropertyChanged() 
        // sin pasarle el nombre de la propiedad como string. El compilador lo inyecta solo.
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}