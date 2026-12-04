using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MokaHouse.Data;
using MokaHouse.Models;

namespace MokaHouse.Controllers
{
    public class CuentaController : Controller
    {
        private readonly AppDbContext _context;

        public CuentaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? mensaje, string? error)
        {
            var usuarios = await _context.Usuarios.OrderByDescending(u => u.Id).ToListAsync();
            var activoId = HttpContext.Session.GetInt32("UsuarioActivoId");
            var activo = usuarios.FirstOrDefault(u => u.Id == activoId) ?? usuarios.FirstOrDefault();

            ViewBag.UsuarioActivo = activo;
            ViewBag.Mensaje = mensaje;
            ViewBag.Error = error;
            return View(usuarios);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar(string nombre, string correo, string? rol)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                return RedirectToAction(nameof(Index), new { error = "Ingresa tu nombre para crear la cuenta." });

            string nomLimpio = nombre.Trim();
            string correoLimpio = string.IsNullOrWhiteSpace(correo)
                ? nomLimpio.ToLower().Replace(" ", ".") + "@mokahouse.local"
                : correo.Trim();

            var existente = await _context.Usuarios.FirstOrDefaultAsync(u => u.Correo.ToLower() == correoLimpio.ToLower());
            if (existente != null)
            {
                HttpContext.Session.SetInt32("UsuarioActivoId", existente.Id);
                return RedirectToAction(nameof(Index), new { mensaje = $"Cuenta encontrada. Se activo la sesion de {existente.Nombre}." });
            }

            var nuevo = new Usuario
            {
                Nombre = nomLimpio,
                Correo = correoLimpio,
                Rol = string.IsNullOrWhiteSpace(rol) ? "Cliente" : rol.Trim(),
                TotalPedidos = 0
            };
            _context.Usuarios.Add(nuevo);
            await _context.SaveChangesAsync();

            var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.Nombre.ToLower() == nomLimpio.ToLower());
            if (cliente == null)
            {
                _context.Clientes.Add(new Cliente { Nombre = nomLimpio });
                await _context.SaveChangesAsync();
            }

            HttpContext.Session.SetInt32("UsuarioActivoId", nuevo.Id);
            return RedirectToAction(nameof(Index), new { mensaje = $"Cuenta creada y activa para {nuevo.Nombre}." });
        }

        [HttpPost]
        public async Task<IActionResult> CambiarCuenta(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario != null)
            {
                HttpContext.Session.SetInt32("UsuarioActivoId", usuario.Id);
                return RedirectToAction(nameof(Index), new { mensaje = $"Ahora estas usando la cuenta de {usuario.Nombre}." });
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
