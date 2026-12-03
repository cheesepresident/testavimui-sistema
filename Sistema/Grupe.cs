using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema
{
    internal class Grupe
    {
        public int GrupeID { get; set; }
        public string GrupesPavadinimas { get; set; }
        public int StudentoID { get; set; }

        MY_DB db = new MY_DB();

        // sukurti funkcija kuri prideda grupes prie duomenu bazes
        public bool insertGrupe(string grupespavadinimas)
        {
            MySqlCommand command = new MySqlCommand("INSERT INTO `grupė`(`Pavadinimas`) VALUES (@gp)", db.getConnection);

            // @gp yra parametrai

            command.Parameters.Add("@gp", MySqlDbType.VarChar).Value = grupespavadinimas;
            



            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();

            return result == 1;
        }

        // sukurti funkcija kuri grazina visu grupiu sarasa is duomenu bazes
        public DataTable getGrupe(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        //Sukurti funkcija kuri atnaujina grupes duomenu bazeje
        public bool updateGrupe(int id, string grupespavadinimas)
        {
            MySqlCommand command = new MySqlCommand("UPDATE `grupė` SET `Pavadinimas`=@gp WHERE `Grupė ID`=@id", db.getConnection);


            // @id @gp yra parametrai
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            command.Parameters.Add("@gp", MySqlDbType.VarChar).Value =grupespavadinimas;
           
            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();
            return result == 1;
        }

        //Sukurti funkcija kuri istrina grupes is duomenu bazes
        public bool deleteGrupe(int id)
        {
            MySqlCommand command = new MySqlCommand("DELETE FROM `grupė` WHERE `Grupė ID`=@id", db.getConnection);

            // @id
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();
            return result == 1;
        }

        public bool updateGrupe(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            db.openConnection();
            int rows = command.ExecuteNonQuery();
            db.closeConnection();
            return rows == 1;
        }
    }

}
