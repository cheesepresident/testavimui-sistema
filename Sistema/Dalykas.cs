using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    internal class Dalykas
    {
        public int DalykasID { get; set; }
        public string DalykoPavadinimas { get; set; }
        public int DestytojasID { get; set; }


        MY_DB db = new MY_DB();

        // sukurti funkcija kuri prideda dalyka prie duomenu bazes
        public bool insertDalyka(string dalykopavadinimas)
        {
            MySqlCommand command = new MySqlCommand("INSERT INTO `dalykas`(`Pavadinimas`) VALUES (@gp)", db.getConnection);

            // @gp yra parametrai

            command.Parameters.Add("@gp", MySqlDbType.VarChar).Value = dalykopavadinimas;




            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();

            return result == 1;
        }

        // sukurti funkcija kuri grazina viso dalyko sarasa is duomenu bazes
        public DataTable getDalyka(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        //Sukurti funkcija kuri atnaujina dalykus duomenu bazeje
        public bool updateDalyka(int id, string dalykopavadinimas)
        {
            MySqlCommand command = new MySqlCommand("UPDATE `dalykas` SET `Pavadinimas`=@gp WHERE `Dalykas ID`=@id", db.getConnection);


            // @id @gp yra parametrai
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            command.Parameters.Add("@gp", MySqlDbType.VarChar).Value = dalykopavadinimas;

            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();
            return result == 1;
        }

        //Sukurti funkcija kuri istrina dalykus is duomenu bazes
        public bool deleteDalyka(int id)
        {
            MySqlCommand command = new MySqlCommand("DELETE FROM `dalykas` WHERE `Dalykas ID`=@id", db.getConnection);

            // @id
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();
            return result == 1;
        }

        public bool updateDalyka(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            db.openConnection();

            bool success = command.ExecuteNonQuery() == 1;

            db.closeConnection();
            return success;
        }


    }
}
