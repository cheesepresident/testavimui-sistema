using System;
using System.Collections.Generic;

namespace Sistema
{
    public class Prisijungimas
    {
        public int PrisijungimasID { get; set; }
        public string Vardas { get; set; }
        public string Slaptazodis { get; set; }
        public string Role { get; set; }   // "Studentas", "Destytojas", "Administratorius"
        public Prisijungimas() { }
        public Prisijungimas(int id, string vardas, string slaptazodis, string role)
        {
            PrisijungimasRules.Validate(id, vardas, slaptazodis, role);

            PrisijungimasID = id;
            Vardas = vardas;
            Slaptazodis = slaptazodis;
            Role = role;
        }
    }

    public static class PrisijungimasRules
    {
        public const int MinSlaptazodisLength = 4;
        public const int MaxSlaptazodisLength = 20;

        public static readonly IReadOnlySet<string> AllowedRoles = new HashSet<string>(StringComparer.Ordinal)
        {
            "Studentas",
            "Destytojas",
            "Administratorius"
        };

        public static bool IsValidId(int id) => id > 0;

        public static bool IsValidVardas(string? vardas) =>
            !string.IsNullOrWhiteSpace(vardas);

        public static bool IsValidSlaptazodis(string? slaptazodis) =>
            !string.IsNullOrWhiteSpace(slaptazodis) &&
            slaptazodis.Length >= MinSlaptazodisLength&&
            slaptazodis.Length <= MaxSlaptazodisLength;

        public static bool IsValidRole(string? role) =>
            !string.IsNullOrWhiteSpace(role) && AllowedRoles.Contains(role);

        public static void Validate(int id, string? vardas, string? slaptazodis, string? role)
        {
            if (!IsValidId(id))
                throw new ArgumentOutOfRangeException(nameof(id), "Prisijungimo ID turi būti teigiamas.");

            if (!IsValidVardas(vardas))
                throw new ArgumentException("Vardas negali būti tuščias.", nameof(vardas));

            if (!IsValidSlaptazodis(slaptazodis))
                throw new ArgumentException(
                    $"Slaptažodis turi būti bent {MinSlaptazodisLength} simbolių ilgio.",
                    nameof(slaptazodis));

            if (!IsValidRole(role))
                throw new ArgumentException(
                    "Neteisinga rolė. Leidžiamos: Studentas, Destytojas, Administratorius.",
                    nameof(role));
        }

        public static void Validate(Prisijungimas prisijungimas)
        {
            ArgumentNullException.ThrowIfNull(prisijungimas);
            Validate(
                prisijungimas.PrisijungimasID,
                prisijungimas.Vardas,
                prisijungimas.Slaptazodis,
                prisijungimas.Role);
        }
    }
}