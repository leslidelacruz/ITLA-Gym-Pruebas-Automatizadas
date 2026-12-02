const API_URL = 'http://localhost:5000/api';
const form = document.getElementById('form-login');
const error = document.getElementById('error-login');

if (sessionStorage.getItem('sesion')) location.replace('index.html');

function mostrarError(texto) {
  error.textContent = texto;
  error.hidden = false;
}

form.addEventListener('submit', async ev => {
  ev.preventDefault();
  error.hidden = true;
  const usuario = form.usuario.value.trim();
  const clave = form.clave.value;
  if (!usuario || !clave) { mostrarError('Escribe el usuario y la contraseña.'); return; }

  const boton = document.getElementById('btn-entrar');
  boton.disabled = true;
  try {
    const resp = await fetch(`${API_URL}/auth/login`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ usuario, clave })
    });
    const datos = await resp.json().catch(() => ({}));
    if (!resp.ok) { mostrarError(datos.mensaje || 'No se pudo iniciar sesión.'); return; }
    sessionStorage.setItem('sesion', datos.usuario);
    location.replace('index.html');
  } catch {
    mostrarError('No se pudo conectar con el servidor.');
  } finally {
    boton.disabled = false;
  }
});
