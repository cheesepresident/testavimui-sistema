using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Sistema
{
    internal class Roles
    {
        public static string GetRole(MySqlConnection conn, int prisijungimasID)
        {
            if (IsAdministratorius(conn, prisijungimasID))
                return "Administratorius";
            if (IsDestytojas(conn, prisijungimasID))
                return "Destytojas";
            if (IsStudentas(conn, prisijungimasID))
                return "Studentas";

            return null;
        }

        private static bool IsAdministratorius(MySqlConnection conn, int id)
        {
            return Exists(conn, "SELECT 1 FROM administratorius WHERE PrisijungimasID=@id LIMIT 1", id);
        }

        private static bool IsDestytojas(MySqlConnection conn, int id)
        {
            return Exists(conn, "SELECT 1 FROM destytojas WHERE PrisijungimasID=@id LIMIT 1", id);
        }

        private static bool IsStudentas(MySqlConnection conn, int id)
        {
            return Exists(conn, "SELECT 1 FROM studentas WHERE PrisijungimasID=@id LIMIT 1", id);
        }

        private static bool Exists(MySqlConnection conn, string sql, int id)
        {
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                var result = cmd.ExecuteScalar();
                return result != null;
            }
        }
    }
    
}
