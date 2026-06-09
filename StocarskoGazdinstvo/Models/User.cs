using System;

namespace StocarskoGazdinstvo.Models
{
    public enum UserRole
    {
        Administrator,
        Pcelar,
        Tehnolog,
        Prodavac,
        Vozac
    }

    public class User
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? PasswordHash { get; set; }
        public string? FullName { get; set; }
        public UserRole Role { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }

        public User() { }

        public User(int id, string username, string passwordHash, string fullName, UserRole role)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            FullName = fullName;
            Role = role;
            IsActive = true;
            CreatedAt = DateTime.Now;
        }
    }
}
