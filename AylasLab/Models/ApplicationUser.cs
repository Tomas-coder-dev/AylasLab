namespace AylasLab.Models
{
    // Solo para usar en memoria, sin BD
    public class ApplicationUser
    {
        public int Id { get; set; }
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;  // texto plano solo para la demo
        public string Role { get; set; } = "User";
    }
}