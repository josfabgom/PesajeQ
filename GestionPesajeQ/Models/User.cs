namespace GestionPesajeQ.Models
{
    public enum UserRole
    {
        Operator,
        Manager,
        Administrator
    }

    public class User
    {
        public int Id { get; set; }

        public string Username { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty; // Store hashed password

        public UserRole Role { get; set; } = UserRole.Operator;

        public bool IsActive { get; set; } = true;

        // Permissions flags (Granular)
        public bool CanEditConfiguration { get; set; }
        public bool CanViewReports { get; set; }
        public bool CanDeleteRecords { get; set; }
    }
}
