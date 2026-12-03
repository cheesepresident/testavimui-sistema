using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
using System.Data;

namespace Sistema
{
    internal class Studentas
    {
        public int StudentasID { get; set; }
        public string Vardas { get; set; }
        public string Pavarde { get; set; }
        public string ElPastas { get; set; }
        public string GrupesId { get; set; }

        MY_DB db = new MY_DB();

        // sukurti funkcija kuri prideda studenta prie duomenu bazes
        public bool insertStudentas(string vardas, string pavarde, string elpastas)
        {
            MySqlCommand command = new MySqlCommand("INSERT INTO `studentas`( `Vardas`, `Pavardė`, `Elektroninis paštas`) VALUES (@v,@p,@e)", db.getConnection);

            // @v, @p, @e, @pris yra parametrai

            command.Parameters.Add("@v", MySqlDbType.VarChar).Value = vardas;
            command.Parameters.Add("@p", MySqlDbType.VarChar).Value = pavarde;
            command.Parameters.Add("@e", MySqlDbType.VarChar).Value = elpastas;

          

            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();

            return result == 1;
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

        //Sukurti funkcija kuri atnaujina studenta duomenu bazeje
        public bool updateStudentas(int id, string vardas, string pavarde, string elpastas)
        {
            MySqlCommand command = new MySqlCommand("UPDATE `studentas` SET `Vardas`=@v,`Pavardė`=@p,`Elektroninis paštas`=@e WHERE `Studentas ID`=@id", db.getConnection);


            // @id @v, @p, @e, @pris yra parametrai
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            command.Parameters.Add("@v", MySqlDbType.VarChar).Value = vardas;
            command.Parameters.Add("@p", MySqlDbType.VarChar).Value = pavarde;
            command.Parameters.Add("@e", MySqlDbType.VarChar).Value = elpastas;
            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();
            return result == 1;
        }

        //Sukurti funkcija kuri istrina studenta is duomenu bazes
        public bool deleteStudentas(int id)
        {
            MySqlCommand command = new MySqlCommand("DELETE FROM `studentas` WHERE `Studentas ID`=@id", db.getConnection);

            // @id
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();
            return result == 1;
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
}
