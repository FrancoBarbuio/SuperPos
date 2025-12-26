using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SuperPOS.ViewModels;

namespace SuperPOS
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // AQUÍ OCURRE LA MAGIA
            // Asignamos una instancia del ViewModel al "DataContext" de la ventana.
            // El DataContext es el objeto de donde la ventana sacará los datos.
            DataContext = new MainViewModel();
        }
    }
}