// Funciones del carrito
function mostrarCarrito() {
    const carrito = JSON.parse(localStorage.getItem('carrito') || '[]');
    // Aquí implementarías la visualización del carrito
    console.log('Carrito:', carrito);
}

function actualizarContadorCarrito() {
    const carrito = JSON.parse(localStorage.getItem('carrito') || '[]');
    const contador = document.getElementById('contadorCarrito');
    if (contador) {
        contador.textContent = carrito.length;
        contador.style.display = carrito.length > 0 ? 'inline' : 'none';
    }
}

// Inicializar
document.addEventListener('DOMContentLoaded', function () {
    actualizarContadorCarrito();

    // Event listener para el botón del carrito
    document.getElementById('btnCarrito')?.addEventListener('click', function (e) {
        e.preventDefault();
        mostrarCarrito();
    });
});