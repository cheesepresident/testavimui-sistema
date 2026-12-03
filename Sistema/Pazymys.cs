using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    internal class Pazymys
    {
        MY_DB db = new MY_DB();
        
        public DataTable GetPazymiai(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }


        public bool InsertPazymys(int studentasId, int dalykasId, int pazymysReiksme)
        {
            MySqlCommand cmd = new MySqlCommand(
                "INSERT INTO `pažymys`(`Dėstytojo įvestas pažymys`, `Dalykas ID`, `Studentas ID`) " +
                "VALUES (@p, @dalykasId, @studentasId)",
                db.getConnection);

            cmd.Parameters.Add("@p", MySqlDbType.Int32).Value = pazymysReiksme;
            cmd.Parameters.Add("@dalykasId", MySqlDbType.Int32).Value = dalykasId;
            cmd.Parameters.Add("@studentasId", MySqlDbType.Int32).Value = studentasId;

            db.openConnection();
            bool ok = cmd.ExecuteNonQuery() == 1;
            db.closeConnection();
            return ok;
        }



        public bool DeletePazymys(int studentasId, int dalykasId, int pazymysReiksme)
        {
            MySqlCommand cmd = new MySqlCommand(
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
            bool ok = cmd.ExecuteNonQuery() == 1;
            db.closeConnection();
            return ok;
        }

    }
}
