using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using StocarskoGazdinstvo.Data;
using StocarskoGazdinstvo.Models;

namespace StocarskoGazdinstvo.Services
{
    
    public class AuthService
    {
        private static AuthService? _instance;
        public static AuthService Instance => _instance ??= new AuthService();

        public User? CurrentUser { get; private set; }
        public bool IsLoggedIn => CurrentUser != null;

        private AuthService() { }

        public (bool success, string message) Login(string? username, string? password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return (false, "Pogrešno korisničko ime ili lozinka.");

            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Username == username && u.IsActive);

            if (user == null || user.PasswordHash != HashPassword(password))
                return (false, "Pogrešno korisničko ime ili lozinka.");

            CurrentUser = user;
            return (true, "Uspešna prijava.");
        }

        public void Logout() => CurrentUser = null;

        public static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }

        public static bool ValidatePassword(string password, out string? error)
        {
            error = null;
            if (password.Length < 8 || password.Length > 20)
            { error = "Lozinka mora imati između 8 i 20 karaktera."; return false; }
            if (!password.Any(char.IsUpper))
            { error = "Lozinka mora sadržati najmanje jedno veliko slovo."; return false; }
            if (!password.Any(char.IsDigit))
            { error = "Lozinka mora sadržati najmanje jedan broj."; return false; }
            if (!password.Any(c => "!@#$%^&*()_+-=[]{}|;':\",./<>?".Contains(c)))
            { error = "Lozinka mora sadržati najmanje jedan specijalni znak."; return false; }
            return true;
        }
    }

    
    public class DataService
    {
        private static DataService? _instance;
        public static DataService Instance => _instance ??= new DataService();
        private DataService() { }

        private AppDbContext Db() => new AppDbContext();

        
        public List<User> GetUsers()           { using var db = Db(); return db.Users.ToList(); }
        public User? GetUser(int id)           { using var db = Db(); return db.Users.Find(id); }
        public void AddUser(User u)            { using var db = Db(); db.Users.Add(u);    db.SaveChanges(); }
        public void UpdateUser(User u)         { using var db = Db(); db.Users.Update(u); db.SaveChanges(); }
        public void DeleteUser(int id) { using var db = new AppDbContext(); var u = db.Users.Find(id); if (u != null) { db.Users.Remove(u); db.SaveChanges(); } }
        public void DeactivateUser(int id)
        {
            using var db = Db();
            var u = db.Users.Find(id);
            if (u != null) { u.IsActive = false; db.SaveChanges(); }
        }

        
        public List<Kosnica> GetKosnice()      { using var db = Db(); return db.Kosnice.ToList(); }
        public void AddKosnica(Kosnica k)      { using var db = Db(); db.Kosnice.Add(k);    db.SaveChanges(); }
        public void UpdateKosnica(Kosnica k)   { using var db = Db(); db.Kosnice.Update(k); db.SaveChanges(); }
        public void DeleteKosnica(int id)
        {
            using var db = Db();
            var k = db.Kosnice.Find(id);
            if (k != null) { db.Kosnice.Remove(k); db.SaveChanges(); }
        }

        
        public List<Proizvodnja> GetProizvodnja() { using var db = Db(); return db.Proizvodnja.ToList(); }
        public void AddProizvodnja(Proizvodnja p)  { using var db = Db(); db.Proizvodnja.Add(p); db.SaveChanges(); }

        
        public List<Selidba> GetSelidbe()      { using var db = Db(); return db.Selidbe.ToList(); }
        public void AddSelidba(Selidba s)      { using var db = Db(); db.Selidbe.Add(s); db.SaveChanges(); }

        
        public List<Proizvod> GetProizvodi()   { using var db = Db(); return db.Proizvodi.ToList(); }
        public void AddProizvod(Proizvod p)    { using var db = Db(); db.Proizvodi.Add(p);    db.SaveChanges(); }
        public void UpdateProizvod(Proizvod p) { using var db = Db(); db.Proizvodi.Update(p); db.SaveChanges(); }
        public void DeleteProizvod(int id) { using var db = Db(); var p = db.Proizvodi.Find(id); if (p != null) { db.Proizvodi.Remove(p); db.SaveChanges(); } }

        
        public List<ZaliheProizvoda> GetZalihe()        { using var db = Db(); return db.Zalihe.ToList(); }
        public void UpdateZalihe(ZaliheProizvoda z)     { using var db = Db(); db.Zalihe.Update(z); db.SaveChanges(); }

        
        public List<ZahtevZaDopunu> GetZahtevi()        { using var db = Db(); return db.Zahtevi.ToList(); }
        public void AddZahtev(ZahtevZaDopunu z)         { using var db = Db(); db.Zahtevi.Add(z); db.SaveChanges(); }
        public void UpdateZahtev(ZahtevZaDopunu z)      { using var db = Db(); db.Zahtevi.Update(z); db.SaveChanges(); }

        
        public List<Isporuka> GetIsporuke()    { using var db = Db(); return db.Isporuke.ToList(); }
        public void AddIsporuka(Isporuka i)    { using var db = Db(); db.Isporuke.Add(i);    db.SaveChanges(); }
        public void UpdateIsporuka(Isporuka i) { using var db = Db(); db.Isporuke.Update(i); db.SaveChanges(); }

        
        public List<Vozilo> GetVozila()        { using var db = Db(); return db.Vozila.ToList(); }
        public void UpdateVozilo(Vozilo v)     { using var db = Db(); db.Vozila.Update(v); db.SaveChanges(); }

        
        public List<FinansijskaTransakcija> GetFinansije()       { using var db = Db(); return db.Finansije.ToList(); }
        public void AddTransakcija(FinansijskaTransakcija t)     { using var db = Db(); db.Finansije.Add(t); db.SaveChanges(); }
    }
}
