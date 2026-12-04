namespace MokaHouse.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Rol { get; set; } = "Cliente";
        public int TotalPedidos { get; set; } = 0;
    }
}
