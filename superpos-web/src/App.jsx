import { useState, useEffect } from 'react'

function App() {
  // --- ESTADOS DE AUTENTICACIÓN ---
  const [token, setToken] = useState(localStorage.getItem('token') || ""); // Recuperar si ya existe
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");

  // --- ESTADOS DE DATOS ---
  const [products, setProducts] = useState([]);
  const [name, setName] = useState("");
  const [price, setPrice] = useState("");
  const [stock, setStock] = useState("");

  // VERIFICA EL PUERTO
  // Si estamos en desarrollo (npm run dev), usa la URL fija del VS Studio.
  // Si estamos en producción (build), usa "/api" (Ruta relativa al mismo dominio/puerto actual).
  const API_URL = import.meta.env.DEV 
      ? "https://localhost:7017/api" 
      : "/api";

  // --- 1. LÓGICA DE LOGIN ---
  const handleLogin = async (e) => {
    e.preventDefault();
    try {
      const response = await fetch(`${API_URL}/Auth/login`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ username, password })
      });

      if (response.ok) {
        const data = await response.json();
        setToken(data.token);
        localStorage.setItem('token', data.token); // Guardar para no perderlo al recargar
        alert("¡Bienvenido al sistema!");
        fetchProducts(); // Cargar productos al entrar
      } else {
        alert("Usuario o contraseña incorrectos");
      }
    } catch (error) {
      console.error("Error de login:", error);
    }
  };

  const handleLogout = () => {
    setToken("");
    localStorage.removeItem('token');
    setProducts([]);
  };

  // --- 2. LÓGICA DE PRODUCTOS (Ahora con Token!) ---
  const fetchProducts = async () => {
    // GET es público en nuestra API, no requiere token obligatoriamente,
    // pero si lo hubiéramos protegido, se enviaría así:
    const response = await fetch(`${API_URL}/Products`);
    if (response.ok) {
      const data = await response.json();
      setProducts(data);
    }
  };

  useEffect(() => {
    fetchProducts(); // Cargar productos al inicio (son públicos)
  }, []);

  const handleCreate = async (e) => {
    e.preventDefault();
    // Validar que tengamos token
    if (!token) { alert("Debes iniciar sesión"); return; }

    const newProduct = {
      id: 0,
      name: name,
      price: parseFloat(price),
      stock: parseInt(stock),
      isLowStock: false
    };

    try {
      const response = await fetch(`${API_URL}/Products`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
          'Authorization': `Bearer ${token}` // <--- AQUÍ ESTÁ LA CLAVE VIP 🗝️
        },
        body: JSON.stringify(newProduct)
      });

      if (response.ok) {
        alert("Producto creado!");
        fetchProducts();
        setName(""); setPrice(""); setStock("");
      } else {
        alert("Error: No tienes permiso (401)");
      }
    } catch (error) {
      console.error(error);
    }
  };

  const handleDelete = async (id) => {
    if (!window.confirm("¿Eliminar?")) return;
    if (!token) { alert("Debes iniciar sesión"); return; }

    const response = await fetch(`${API_URL}/Products/${id}`, {
      method: 'DELETE',
      headers: {
        'Authorization': `Bearer ${token}` // <--- AQUÍ ESTÁ LA CLAVE VIP 🗝️
      }
    });

    if (response.ok) {
      fetchProducts();
    } else {
      alert("Error: No tienes permiso (401)");
    }
  };

  // --- 3. INTERFAZ (Renderizado Condicional) ---
  return (
    <div style={{ padding: '40px', fontFamily: 'Arial', maxWidth: '800px', margin: '0 auto' }}>
      <header style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '20px' }}>
        <h1>🛒 SuperPOS Seguro</h1>
        
        {/* Si hay token, mostramos botón Salir. Si no, Formulario de Login */}
        {token ? (
          <div>
            <span style={{ marginRight: '10px', color: 'green' }}>🟢 Admin Conectado</span>
            <button onClick={handleLogout} style={{ padding: '5px 10px', cursor: 'pointer' }}>Cerrar Sesión</button>
          </div>
        ) : (
          <form onSubmit={handleLogin} style={{ display: 'flex', gap: '5px' }}>
            <input type="text" placeholder="User (admin)" value={username} onChange={e => setUsername(e.target.value)} required />
            <input type="password" placeholder="Pass (1234)" value={password} onChange={e => setPassword(e.target.value)} required />
            <button type="submit" style={{ background: '#007acc', color: 'white', border: 'none', padding: '5px 10px', cursor: 'pointer' }}>Entrar</button>
          </form>
        )}
      </header>

      {/* Solo mostramos el formulario de crear si estamos logueados */}
      {token && (
        <div style={{ background: '#f0f0f0', padding: '15px', borderRadius: '8px', marginBottom: '20px' }}>
          <h3>➕ Nuevo Producto (Solo Admins)</h3>
          <form onSubmit={handleCreate} style={{ display: 'flex', gap: '10px' }}>
            <input type="text" placeholder="Nombre" value={name} onChange={e => setName(e.target.value)} required />
            <input type="number" placeholder="Precio" value={price} onChange={e => setPrice(e.target.value)} required />
            <input type="number" placeholder="Stock" value={stock} onChange={e => setStock(e.target.value)} required />
            <button type="submit" style={{ background: 'green', color: 'white', border: 'none', padding: '8px', cursor: 'pointer' }}>Guardar</button>
          </form>
        </div>
      )}

      <table style={{ width: '100%', borderCollapse: 'collapse' }}>
        <thead>
          <tr style={{ background: '#333', color: 'white' }}>
            <th>ID</th><th>Producto</th><th>Precio</th><th>Stock</th><th>Acción</th>
          </tr>
        </thead>
        <tbody>
          {products.map(p => (
            <tr key={p.id} style={{ borderBottom: '1px solid #ccc' }}>
              <td style={{ textAlign: 'center' }}>{p.id}</td>
              <td>{p.name}</td>
              <td>${p.price}</td>
              <td>{p.stock}</td>
              <td style={{ textAlign: 'center' }}>
                {/* El botón eliminar solo funciona si estás logueado, pero lo mostramos para ver el error si intentas sin loguearte */}
                <button onClick={() => handleDelete(p.id)} style={{ cursor: 'pointer' }}>🗑️</button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

export default App