using MySql.Data.MySqlClient;
using System;
using System.Data;

namespace Sistema
{
    public interface IPazymysRepository
    {
        DataTable GetPazymiai(MySqlCommand command);
        int InsertPazymys(int studentasId, int dalykasId, int pazymysReiksme);
        int DeletePazymys(int studentasId, int dalykasId, int pazymysReiksme);
    }

    internal class MySqlPazymysRepository : IPazymysRepository
    {
        private readonly MY_DB db = new MY_DB();

        public DataTable GetPazymiai(MySqlCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);

            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        public int InsertPazymys(int studentasId, int dalykasId, int pazymysReiksme)
        {
            using MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO `pažymys`(`Dėstytojo įvestas pažymys`, `Dalykas ID`, `Studentas ID`) " +
                "VALUES (@p, @dalykasId, @studentasId)",
                db.getConnection);

            cmd.Parameters.Add("@p", MySqlDbType.Int32).Value = pazymysReiksme;
            cmd.Parameters.Add("@dalykasId", MySqlDbType.Int32).Value = dalykasId;
            cmd.Parameters.Add("@studentasId", MySqlDbType.Int32).Value = studentasId;

            db.openConnection();
            try
            {
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                db.closeConnection();
            }
        }

        public int DeletePazymys(int studentasId, int dalykasId, int pazymysReiksme)
        {
            using MySqlCommand cmd = new MySqlCommand(
                "DELETE FROM `pažymys` " +
                "WHERE `Studentas ID` = @studentasId " +
                "AND `Dalykas ID` = @dalykasId " +
                "AND `Dėstytojo įvestas pažymys` = @paz " +
                "LIMIT 1",
                db.getConnection);

            cmd.Parameters.Add("@studentasId", MySqlDbType.Int32).Value = studentasId;
            cmd.Parameters.Add("@dalykasId", MySqlDbType.Int32).Value = dalykasId;
            cmd.Parameters.Add("@paz", MySqlDbType.Int32).Value = pazymysReiksme;

            db.openConnection();
            try
            {
                return cmd.ExecuteNonQuery();
            }
            finally
            {
                db.closeConnection();
            }
        }
    }

    internal class Pazymys
    {
        private readonly IPazymysRepository _repository;

        public Pazymys() : this(new MySqlPazymysRepository())
        {
        }

        internal Pazymys(IPazymysRepository repository)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        }

        public DataTable GetPazymiai(MySqlCommand command)
        {
            ArgumentNullException.ThrowIfNull(command);
            return _repository.GetPazymiai(command);
        }

        public bool InsertPazymys(int studentasId, int dalykasId, int pazymysReiksme)
        {
            PazymysRules.ValidateInsertInput(studentasId, dalykasId, pazymysReiksme);
            int affectedRows = _repository.InsertPazymys(studentasId, dalykasId, pazymysReiksme);
            return PazymysRules.WasSingleRowAffected(affectedRows);
        }

        public bool DeletePazymys(int studentasId, int dalykasId, int pazymysReiksme)
        {
            PazymysRules.ValidateInsertInput(studentasId, dalykasId, pazymysReiksme);
            int affectedRows = _repository.DeletePazymys(studentasId, dalykasId, pazymysReiksme);
            return PazymysRules.WasSingleRowAffected(affectedRows);
        }
    }

    public static class PazymysRules
    {
        public const int MinPazymys = 1;
        public const int MaxPazymys = 10;

        public static bool IsValidPazymys(int pazymys) =>
            pazymys >= MinPazymys && pazymys <= MaxPazymys;

        public static void ValidateInsertInput(int studentasId, int dalykasId, int pazymysReiksme)
        {
            if (studentasId <= 0)
                throw new ArgumentOutOfRangeException(nameof(studentasId), "Studento ID turi būti teigiamas.");

            if (dalykasId <= 0)
                throw new ArgumentOutOfRangeException(nameof(dalykasId), "Dalyko ID turi būti teigiamas.");

            if (!IsValidPazymys(pazymysReiksme))
                throw new ArgumentOutOfRangeException(nameof(pazymysReiksme), "Pažymys turi būti nuo 1 iki 10.");
        }

        public static bool WasSingleRowAffected(int affectedRows) => affectedRows == 1;
    }
}