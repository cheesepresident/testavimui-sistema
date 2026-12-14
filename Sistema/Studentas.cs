using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using MySql.Data.MySqlClient;
using System.Data;
using System.Net.Mail;

namespace Sistema
{
    public class Studentas
    {
        private const int MySqlDuplicateEntryError = 1062;

        private string _vardas = string.Empty;
        private string _pavarde = string.Empty;
        private string _elPastas = string.Empty;
        private string _grupesId = string.Empty;

        public int StudentasID { get; set; }

        public string Vardas
        {
            get => _vardas;
            set
            {
                string normalized = StudentasRules.NormalizeName(value);
                if (string.IsNullOrWhiteSpace(normalized) || !StudentasRules.NameRegex.IsMatch(normalized))
                    throw new ArgumentException("Vardas turi būti 2–50 simbolių ir sudarytas tik iš raidžių.", nameof(Vardas));

                _vardas = normalized;
            }
        }

        public string Pavarde
        {
            get => _pavarde;
            set
            {
                string normalized = StudentasRules.NormalizeName(value);
                if (string.IsNullOrWhiteSpace(normalized) || !StudentasRules.NameRegex.IsMatch(normalized))
                    throw new ArgumentException("Pavardė turi būti 2–50 simbolių ir sudaryta tik iš raidžių.", nameof(Pavarde));

                _pavarde = normalized;
            }
        }

        public string ElPastas
        {
            get => _elPastas;
            set
            {
                string normalized = StudentasRules.NormalizeEmail(value);
                if (string.IsNullOrWhiteSpace(normalized) || normalized.Length > 100 || !StudentasRules.IsValidEmailFormat(normalized))
                    throw new ArgumentException("Netinkamas elektroninio pašto formatas.", nameof(ElPastas));

                _elPastas = normalized;
            }
        }

        public string GrupesId
        {
            get => _grupesId;
            set
            {
                string trimmed = (value ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(trimmed) && trimmed.Length > 20)
                    throw new ArgumentException("Grupės ID negali viršyti 20 simbolių.", nameof(GrupesId));

                _grupesId = trimmed;
            }
        }

        MY_DB db = new MY_DB();

        public Studentas()
        {
        }

        public Studentas(string vardas, string pavarde, string elPastas, string grupesId = "")
            : this(0, vardas, pavarde, elPastas, grupesId)
        {
        }

        public Studentas(int studentasId, string vardas, string pavarde, string elPastas, string grupesId = "")
        {
            if (studentasId < 0)
                throw new ArgumentOutOfRangeException(nameof(studentasId), "Studento ID negali būti neigiamas.");

            StudentasID = studentasId;
            Vardas = vardas;
            Pavarde = pavarde;
            ElPastas = elPastas;
            GrupesId = grupesId;
        }

        // sukurti funkcija kuri prideda studenta prie duomenu bazes
        public bool insertStudentas(string vardas, string pavarde, string elpastas)
        {
            StudentasRules.ValidateForInsert(vardas, pavarde, elpastas);

            MySqlCommand command = new MySqlCommand(
                "INSERT INTO `studentas`( `Vardas`, `Pavardė`, `Elektroninis paštas`) VALUES (@v,@p,@e)",
                db.getConnection);

            // @v, @p, @e yra parametrai
            command.Parameters.Add("@v", MySqlDbType.VarChar).Value = StudentasRules.NormalizeName(vardas);
            command.Parameters.Add("@p", MySqlDbType.VarChar).Value = StudentasRules.NormalizeName(pavarde);
            command.Parameters.Add("@e", MySqlDbType.VarChar).Value = StudentasRules.NormalizeEmail(elpastas);

            try
            {
                db.openConnection();
                int result = command.ExecuteNonQuery();
                return result == 1;
            }
            catch (MySqlException ex) when (ex.Number == MySqlDuplicateEntryError)
            {
                throw new InvalidOperationException("Studentas su tokiu elektroniniu paštu jau egzistuoja.", ex);
            }
            finally
            {
                db.closeConnection();
            }
        }

        // sukurti funkcija kuri grazina visu studentu sarasa is duomenu bazes
        public DataTable getStudentas(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        // Sukurti funkcija kuri atnaujina studenta duomenu bazeje
        public bool updateStudentas(int id, string vardas, string pavarde, string elpastas)
        {
            StudentasRules.ValidateForUpdate(id, vardas, pavarde, elpastas);

            MySqlCommand command = new MySqlCommand(
                "UPDATE `studentas` SET `Vardas`=@v,`Pavardė`=@p,`Elektroninis paštas`=@e WHERE `Studentas ID`=@id",
                db.getConnection);

            // @id, @v, @p, @e yra parametrai
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            command.Parameters.Add("@v", MySqlDbType.VarChar).Value = StudentasRules.NormalizeName(vardas);
            command.Parameters.Add("@p", MySqlDbType.VarChar).Value = StudentasRules.NormalizeName(pavarde);
            command.Parameters.Add("@e", MySqlDbType.VarChar).Value = StudentasRules.NormalizeEmail(elpastas);

            try
            {
                db.openConnection();
                int result = command.ExecuteNonQuery();
                return result == 1;
            }
            catch (MySqlException ex) when (ex.Number == MySqlDuplicateEntryError)
            {
                throw new InvalidOperationException("Kitas studentas jau naudoja šį elektroninį paštą.", ex);
            }
            finally
            {
                db.closeConnection();
            }
        }

        // Sukurti funkcija kuri istrina studenta is duomenu bazes
        public bool deleteStudentas(int id)
        {
            StudentasRules.ValidateForDelete(id);

            MySqlCommand command = new MySqlCommand(
                "DELETE FROM `studentas` WHERE `Studentas ID`=@id",
                db.getConnection);

            // @id
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;

            try
            {
                db.openConnection();
                int result = command.ExecuteNonQuery();
                return result == 1;
            }
            finally
            {
                db.closeConnection();
            }
        }

        public DataTable getStudentus(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }
    }

    public static class StudentasRules
    {
        private static readonly MY_DB db = new MY_DB();

        // Leidžiamos tik lietuviškos ir lotyniškos raidės, tarpai ir brūkšneliai
        internal static readonly Regex NameRegex = new Regex(@"^[\p{L}\s\-]{2,50}$", RegexOptions.Compiled);

        public static string NormalizeName(string value)
        {
            return (value ?? string.Empty).Trim();
        }

        public static string NormalizeEmail(string email)
        {
            return (email ?? string.Empty).Trim().ToLowerInvariant();
        }

        public static void ValidateForInsert(string vardas, string pavarde, string elpastas, string grupesId = null)
        {
            ValidateCommonFields(vardas, pavarde, elpastas, grupesId);

            if (IsEmailTaken(elpastas))
            {
                throw new InvalidOperationException("Studentas su tokiu elektroniniu paštu jau egzistuoja.");
            }
        }

        public static void ValidateForUpdate(int id, string vardas, string pavarde, string elpastas, string grupesId = null)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Netinkamas studento ID.");
            }

            ValidateCommonFields(vardas, pavarde, elpastas, grupesId);

            if (IsEmailTaken(elpastas, excludeId: id))
            {
                throw new InvalidOperationException("Kitas studentas jau naudoja šį elektroninį paštą.");
            }
        }

        public static void ValidateForDelete(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(id), "Netinkamas studento ID.");
            }

            if (!StudentExists(id))
            {
                throw new InvalidOperationException("Studentas su nurodytu ID nerastas.");
            }
        }

        private static void ValidateCommonFields(string vardas, string pavarde, string elpastas, string grupesId)
        {
            string cleanVardas = NormalizeName(vardas);
            string cleanPavarde = NormalizeName(pavarde);
            string cleanEmail = NormalizeEmail(elpastas);

            if (string.IsNullOrWhiteSpace(cleanVardas) || !NameRegex.IsMatch(cleanVardas))
            {
                throw new ArgumentException("Vardas turi būti 2–50 simbolių ir sudarytas tik iš raidžių.");
            }

            if (string.IsNullOrWhiteSpace(cleanPavarde) || !NameRegex.IsMatch(cleanPavarde))
            {
                throw new ArgumentException("Pavardė turi būti 2–50 simbolių ir sudaryta tik iš raidžių.");
            }

            if (string.IsNullOrWhiteSpace(cleanEmail) || cleanEmail.Length > 100 || !IsValidEmailFormat(cleanEmail))
            {
                throw new ArgumentException("Netinkamas elektroninio pašto formatas.");
            }

            if (!string.IsNullOrWhiteSpace(grupesId) && grupesId.Trim().Length > 20)
            {
                throw new ArgumentException("Grupės ID negali viršyti 20 simbolių.");
            }
        }

        public static bool IsValidEmailFormat(string email)
        {
            try
            {
                var addr = new MailAddress(email);
                return addr.Address == email && email.Contains(".");
            }
            catch
            {
                return false;
            }
        }

        public static bool IsEmailTaken(string elpastas, int? excludeId = null)
        {
            string cleanEmail = NormalizeEmail(elpastas);

            string sql = excludeId.HasValue
                ? "SELECT COUNT(*) FROM `studentas` WHERE LOWER(TRIM(`Elektroninis paštas`)) = @e AND `Studentas ID` <> @id"
                : "SELECT COUNT(*) FROM `studentas` WHERE LOWER(TRIM(`Elektroninis paštas`)) = @e";

            MySqlCommand command = new MySqlCommand(sql, db.getConnection);
            command.Parameters.Add("@e", MySqlDbType.VarChar).Value = cleanEmail;

            if (excludeId.HasValue)
            {
                command.Parameters.Add("@id", MySqlDbType.Int32).Value = excludeId.Value;
            }

            try
            {
                db.openConnection();
                long count = Convert.ToInt64(command.ExecuteScalar());
                return count > 0;
            }
            finally
            {
                db.closeConnection();
            }
        }

        public static bool StudentExists(int id)
        {
            MySqlCommand command = new MySqlCommand(
                "SELECT COUNT(*) FROM `studentas` WHERE `Studentas ID` = @id",
                db.getConnection);

            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;

            try
            {
                db.openConnection();
                long count = Convert.ToInt64(command.ExecuteScalar());
                return count > 0;
            }
            finally
            {
                db.closeConnection();
            }
        }
    }
}