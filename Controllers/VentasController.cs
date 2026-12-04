using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MokaHouse.Data;
using MokaHouse.Models;

namespace MokaHouse.Controllers
{
    public class VentasController : Controller
    {
        private readonly AppDbContext _context;

        public VentasController(AppDbContext context)
        {
            _context = context;
        }

        private async Task CargarResumenEstadistico()
        {
            var ventas = await _context.Ventas.ToListAsync();
            var montos = ventas.Select(v => v.Total).ToList();
            var usuarios = await _context.Usuarios.OrderByDescending(u => u.Id).ToListAsync();
            var activoId = HttpContext.Session.GetInt32("UsuarioActivoId");
            var activo = usuarios.FirstOrDefault(u => u.Id == activoId) ?? usuarios.FirstOrDefault();

            ViewBag.UsuarioActivo = activo;
            ViewBag.Usuarios = usuarios;
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.TotalVentas = ventas.Count;
            ViewBag.IngresoTotal = montos.Count > 0 ? montos.Sum() : 0;
            ViewBag.Media = montos.Count > 0 ? montos.Average() : 0;
            ViewBag.Minimo = montos.Count > 0 ? montos.Min() : 0;
            ViewBag.Maximo = montos.Count > 0 ? montos.Max() : 0;
            ViewBag.Moda = montos.Count > 0
                ? montos.GroupBy(x => x).OrderByDescending(g => g.Count()).First().Key
                : 0;
        }

        public async Task<IActionResult> Index()
        {
            await CargarResumenEstadistico();
            var ultimasVentas = await _context.Ventas
                .Include(v => v.Producto)
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.Id)
                .Take(5)
                .ToListAsync();
            return View(ultimasVentas);
        }

        public async Task<IActionResult> NuevaVenta(string? error)
        {
            await CargarResumenEstadistico();
            ViewBag.Error = error;
            ViewBag.Productos = await _context.Productos.OrderBy(p => p.Nombre).ToListAsync();
            return View();
        }

        public async Task<IActionResult> Historial(string? mensaje)
        {
            await CargarResumenEstadistico();
            ViewBag.Mensaje = mensaje;
            var ventas = await _context.Ventas
                .Include(v => v.Producto)
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.Id)
                .ToListAsync();
            return View(ventas);
        }

        public async Task<IActionResult> Inventario()
        {
            await CargarResumenEstadistico();
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .OrderBy(p => p.Nombre)
                .ToListAsync();
            return View(productos);
        }

        public async Task<IActionResult> Estadisticas()
        {
            await CargarResumenEstadistico();
            var ventas = await _context.Ventas
                .Include(v => v.Producto)
                .OrderByDescending(v => v.Id)
                .ToListAsync();
            return View(ventas);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(string clienteNombre, string productoNombre, int cantidad, double precioUnitario)
        {
            if (cantidad <= 0 || precioUnitario <= 0)
                return RedirectToAction(nameof(NuevaVenta), new { error = "Cantidad y precio deben ser mayores a cero." });

            var activoId = HttpContext.Session.GetInt32("UsuarioActivoId");
            var usuarioActivo = activoId.HasValue
                ? await _context.Usuarios.FindAsync(activoId.Value)
                : await _context.Usuarios.FirstOrDefaultAsync();

            string nomCliente = !string.IsNullOrWhiteSpace(clienteNombre)
                ? clienteNombre.Trim()
                : (usuarioActivo != null ? usuarioActivo.Nombre : "Invitado");

            string nomProducto = string.IsNullOrWhiteSpace(productoNombre) ? "Cafe Latte" : productoNombre.Trim();

            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nomCliente.ToLower());
            if (cliente == null)
            {
                cliente = new Cliente { Nombre = nomCliente };
                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();
            }

            var categoria = await _context.Categorias.FirstOrDefaultAsync();
            if (categoria == null)
            {
                categoria = new Categoria { Nombre = "Cafeteria" };
                _context.Categorias.Add(categoria);
                await _context.SaveChangesAsync();
            }

            var producto = await _context.Productos.FirstOrDefaultAsync(p => p.Nombre.ToLower() == nomProducto.ToLower());
            if (producto == null)
            {
                producto = new Producto
                {
                    Nombre = nomProducto,
                    Precio = precioUnitario,
                    Stock = Math.Max(cantidad + 25, 30),
                    CategoriaId = categoria.Id
                };
                _context.Productos.Add(producto);
                await _context.SaveChangesAsync();
            }

            if (producto.Stock < cantidad)
                return RedirectToAction(nameof(NuevaVenta), new { error = $"Stock insuficiente para {producto.Nombre}. Disponible: {producto.Stock}" });

            producto.Precio = precioUnitario;
            producto.Stock -= cantidad;
            await _context.SaveChangesAsync();

            int pedidosPrevios = await _context.Ventas.CountAsync(v => v.ClienteId == cliente.Id);
            int pedidoActual = pedidosPrevios + 1;
            bool aplicaDescuento = pedidoActual % 3 == 0;
            double subtotal = cantidad * precioUnitario;
            double totalFinal = aplicaDescuento ? Math.Round(subtotal * 0.90, 2) : Math.Round(subtotal, 2);

            if (usuarioActivo != null && usuarioActivo.Nombre.ToLower() == nomCliente.ToLower())
            {
                usuarioActivo.TotalPedidos = pedidoActual;
                await _context.SaveChangesAsync();
            }

            var venta = new Venta
            {
                Fecha = DateTime.Now,
                ClienteId = cliente.Id,
                ProductoId = producto.Id,
                Cantidad = cantidad,
                Total = totalFinal
            };
            _context.Ventas.Add(venta);
            await _context.SaveChangesAsync();

            string msg = aplicaDescuento
                ? $"Venta #{pedidoActual} de {cliente.Nombre}: 10%% de descuento aplicado. Total: {totalFinal:0.00}"
                : $"Venta #{pedidoActual} registrada para {cliente.Nombre}. Total: {totalFinal:0.00}";

            return RedirectToAction(nameof(Historial), new { mensaje = msg });
        }

        [HttpPost]
        public async Task<IActionResult> Eliminar(int id)
        {
            var venta = await _context.Ventas.FindAsync(id);
            if (venta != null)
            {
                _context.Ventas.Remove(venta);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Historial), new { mensaje = "Venta eliminada del historial." });
        }
    }
}
