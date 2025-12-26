using Microsoft.EntityFrameworkCore;
using SuperPOS.Data; // <--- Importante
using SuperPOS.Models;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SuperPOS.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        // Contexto de Base de Datos
        private readonly AppDbContext _context;

        public ObservableCollection<Product> Products { get; set; }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get { return _selectedProduct; }
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                (RestockCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand RestockCommand { get; }
        public ICommand AddCommand { get; }
        public ICommand DeleteCommand { get; }

        public MainViewModel()
        {
            // 1. Inicializamos la DB
            _context = new AppDbContext();

            // "Aseguramos" que la DB exista (útil si mueves el ejecutable)
            _context.Database.EnsureCreated();

            // 2. Cargamos los datos reales de la DB
            // .ToList() ejecuta el SELECT * FROM Products
            var dbProducts = _context.Products.ToList();
            Products = new ObservableCollection<Product>(dbProducts);

            // Comandos
            RestockCommand = new RelayCommand(ExecuteRestock, CanExecuteRestock);
            AddCommand = new RelayCommand(ExecuteAdd);
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
        }

        private void ExecuteAdd(object obj)
        {
            var newProduct = new Product
            {
                // NO asignamos ID manualmente. SQL Server lo generará (Identity).
                Name = "Nuevo Producto",
                Price = 0,
                Stock = 0
            };

            // 1. Agregar al contexto (Memoria de EF)
            _context.Products.Add(newProduct);

            // 2. Guardar en SQL Server (Aquí se genera el ID real)
            _context.SaveChanges();

            // 3. Agregar a la UI (La ObservableCollection)
            Products.Add(newProduct);
            SelectedProduct = newProduct;
        }

        // Valida si el botón eliminar debe estar activo (Solo si hay un producto seleccionado)
        private bool CanExecuteDelete(object obj)
        {
            return SelectedProduct != null;
        }

        private void ExecuteDelete(object obj)
        {
            if (SelectedProduct != null)
            {
                var result = MessageBox.Show($"¿Eliminar '{SelectedProduct.Name}'?", "Confirmar", MessageBoxButton.YesNo, MessageBoxImage.Warning);
                if (result == MessageBoxResult.Yes)
                {
                    // 1. Borrar de la DB
                    _context.Products.Remove(SelectedProduct);
                    _context.SaveChanges();

                    // 2. Borrar de la UI
                    Products.Remove(SelectedProduct);
                    SelectedProduct = null;
                }
            }
        }

        private bool CanExecuteRestock(object obj) => SelectedProduct != null && SelectedProduct.Stock < 5;

        private void ExecuteRestock(object obj)
        {
            SelectedProduct.Stock = 50;

            // EF Core rastrea los cambios. Al llamar SaveChanges, detecta que el Stock cambió y hace el UPDATE.
            _context.SaveChanges();

            OnPropertyChanged(nameof(SelectedProduct));
            (RestockCommand as RelayCommand)?.RaiseCanExecuteChanged();

            MessageBox.Show("Stock actualizado en Base de Datos!");
        }

        // Un pequeño truco: Cuando editas el nombre/precio en la caja de texto,
        // necesitamos guardar esos cambios también. Por ahora, agregaremos un botón "Guardar Cambios"
        // o asumiremos que se guardan al hacer Restock. 
        // Para ser estrictos, deberíamos tener un botón "Guardar" explícito.
    }
}

/*
using SuperPOS.Models;
using System.Collections.ObjectModel; // <--- OBLIGATORIO para ObservableCollection
using System.Windows.Input;
using System.Windows;
using System.Linq; // <--- System.Linq para usar .Max()

namespace SuperPOS.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        // 1. LA COLECCIÓN (Nuestra base de datos en memoria por ahora)
        // Usamos ObservableCollection para que la Grid se actualice sola si agregamos filas.
        public ObservableCollection<Product> Products { get; set; }

        // 2. EL PRODUCTO SELECCIONADO
        // Este es el puente entre la Lista y el Formulario de la derecha.
        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get { return _selectedProduct; }
            set
            {
                _selectedProduct = value;
                OnPropertyChanged();
                // Importante: El comando "Reponer Stock" depende de cual producto esté seleccionado,
                // así que avisamos al comando que re-evalúe si puede ejecutarse.
                (RestockCommand as RelayCommand)?.RaiseCanExecuteChanged();

                (DeleteCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }
        public ICommand RestockCommand { get; }
        public ICommand AddCommand { get; }    
        public ICommand DeleteCommand { get; } 

        public MainViewModel()
        {
            // Carga de datos de prueba (Mocking)
            Products = new ObservableCollection<Product>
            {
                new Product { Id = 1, Name = "Laptop Gamer", Price = 1500.00m, Stock = 3 },
                new Product { Id = 2, Name = "Mouse Óptico", Price = 25.50m, Stock = 100 },
                new Product { Id = 3, Name = "Teclado Mecánico", Price = 80.00m, Stock = 0 }, // Stock 0
                new Product { Id = 4, Name = "Monitor 4K", Price = 400.00m, Stock = 5 }
            };

            // Inicializamos el comando
            RestockCommand = new RelayCommand(ExecuteRestock, CanExecuteRestock);

            // 2. INICIALIZAR LOS NUEVOS COMANDOS
            // Agregar siempre se puede (no requiere segundo parámetro CanExecute)
            AddCommand = new RelayCommand(ExecuteAdd);

            // Eliminar solo se puede si hay algo seleccionado
            DeleteCommand = new RelayCommand(ExecuteDelete, CanExecuteDelete);
        }

        // --- LÓGICA DE AGREGAR ---
        private void ExecuteAdd(object obj)
        {
            // Generamos un ID nuevo (En una app real, esto lo hace la Base de Datos)
            // Buscamos el ID máximo actual y le sumamos 1. Si la lista está vacía, empezamos en 1.
            int newId = Products.Count > 0 ? Products.Max(p => p.Id) + 1 : 1;

            var newProduct = new Product
            {
                Id = newId,
                Name = "Nuevo Producto",
                Price = 0,
                Stock = 0
            };

            // ¡MAGIA! Al hacer Add, la tabla visual crea la fila automáticamente.
            Products.Add(newProduct);

            // Seleccionamos el nuevo producto para que el usuario pueda editarlo de inmediato
            SelectedProduct = newProduct;
        }

        // --- LÓGICA DE ELIMINAR ---
        private bool CanExecuteDelete(object obj)
        {
            // Solo activar el botón "Eliminar" si hay un producto seleccionado
            return SelectedProduct != null;
        }

        private void ExecuteDelete(object obj)
        {
            if (SelectedProduct != null)
            {
                // Preguntar confirmación es una buena práctica de UX (Experiencia de Usuario)
                var result = MessageBox.Show($"¿Estás seguro de eliminar '{SelectedProduct.Name}'?",
                                             "Confirmar",
                                             MessageBoxButton.YesNo,
                                             MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    // ¡MAGIA! Al hacer Remove, la fila desaparece de la tabla sola.
                    Products.Remove(SelectedProduct);

                    // Limpiamos la selección para evitar errores
                    SelectedProduct = null;
                }
            }
        }
        
        // --- LÓGICA DE RESTOCK ---
        private bool CanExecuteRestock(object obj)
        {
            // Validamos que HAYA algo seleccionado Y que su stock sea bajo
            return SelectedProduct != null && SelectedProduct.Stock < 5;
        }

        private void ExecuteRestock(object obj)
        {
            // Como SelectedProduct es una referencia al objeto en la lista,
            // al modificarlo aquí, se actualiza en la lista automáticamente.
            SelectedProduct.Stock = 50;

            // Forzamos notificaciones por seguridad
            OnPropertyChanged(nameof(SelectedProduct));
            // Actualizamos estado del botón
            (RestockCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }
    }
}*/

/* 
using SuperPOS.Models;
using System.Windows.Input; // Necesario para ICommand
using System.Windows;       // Necesario para MessageBox

namespace SuperPOS.ViewModels
{
    // Heredamos de ViewModelBase para tener acceso a OnPropertyChanged
    public class MainViewModel : ViewModelBase
    {
        private Product _selectedProduct;

        // 1. Declaramos el Comando (Esto es lo que el botón va a "tocar")
        public ICommand RestockCommand { get; }

        // Constructor: Aquí inicializamos datos de prueba (Mock Data)
        public MainViewModel()
        {
            _selectedProduct = new Product
            {
                Id = 1,
                Name = "Laptop Gamer",
                Price = 1500.00m,
                Stock = 3
            };

            // 2. Inicializamos el comando
            // El primer parámetro es la Acción (qué hacer).
            // El segundo parámetro es la Condición (¿cuándo se puede hacer?).
            RestockCommand = new RelayCommand(ExecuteRestock, CanExecuteRestock);
        }

        // La lógica de "¿Se puede pulsar el botón?"
        private bool CanExecuteRestock(object obj)
        {
            // Solo permitir reponer stock si es menor a 5
            return SelectedProduct != null && SelectedProduct.Stock < 5;
        }

        // La acción real
        private void ExecuteRestock(object obj)
        {
            SelectedProduct.Stock = 50;

            // Avisamos a la vista que 'SelectedProduct' cambió (para refrescar todo)
            // O mejor aún, como Stock está dentro de Product, y Product es una clase simple,
            // necesitamos avisar que la propiedad Stock cambió. 
            // PERO: Como Product es un modelo simple (POCO), la vista no se enterará automáticamente
            // a menos que Product implemente INotifyPropertyChanged o forcemos la actualización.

            // TRUCO RÁPIDO PARA HOY: Forzamos refrescar todo el objeto producto
            OnPropertyChanged(nameof(SelectedProduct));

            MessageBox.Show("¡Stock reabastecido a 50!");
        }

        // PROPIEDAD PUBLICA (Lo que la vista va a ver)
        public Product SelectedProduct
        {
            get { return _selectedProduct; }
            set
            {
                _selectedProduct = value;
                // ¡IMPORTANTE! 
                // Si cambiamos el producto entero, avisamos a la vista.
                OnPropertyChanged();
            }
        }
    }
}
*/