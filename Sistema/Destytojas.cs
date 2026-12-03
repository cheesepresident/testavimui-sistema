using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Sistema
{
    internal class Destytojas
    {  
        public int DestytojasID { get; set; }
        public string vardas { get; set; }
        public string pavarde { get; set; }
        public string elektroninisPastas { get; set; }
        public int prisijungimoID { get; set; }
        public Prisijungimas Pris { get; }

        internal void Show()
        {
            throw new NotImplementedException();
        }
        MY_DB db = new MY_DB();

        // sukurti funkcija kuri prideda destytoju prie duomenu bazes
        public bool insertDestytojas(string vardas, string pavarde, string elpastas)
        {
            MySqlCommand command = new MySqlCommand("INSERT INTO `dėstytojas`( `Vardas`, `Pavardė`, `Elektroninis paštas`) VALUES (@v,@p,@e)", db.getConnection);

            // @v, @p, @e, @pris yra parametrai

            command.Parameters.Add("@v", MySqlDbType.VarChar).Value = vardas;
            command.Parameters.Add("@p", MySqlDbType.VarChar).Value = pavarde;
            command.Parameters.Add("@e", MySqlDbType.VarChar).Value = elpastas;



            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();

            return result == 1;
        }

        // sukurti funkcija kuri grazina visu destytoju sarasa is duomenu bazes
        public DataTable getDestytojas(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }

        //Sukurti funkcija kuri atnaujina destytojus duomenu bazeje
        public bool updateDestytojas(int id, string vardas, string pavarde, string elpastas)
        {
            MySqlCommand command = new MySqlCommand("UPDATE `dėstytojas` SET `Vardas`=@v,`Pavardė`=@p,`Elektroninis paštas`=@e WHERE `Dėstytojas ID`=@id", db.getConnection);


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

        //Sukurti funkcija kuri istrina destytojus is duomenu bazes
        public bool deleteDestytojas(int id)
        {
            MySqlCommand command = new MySqlCommand("DELETE FROM `dėstytojas` WHERE `Dėstytojas ID`=@id", db.getConnection);

            // @id
            command.Parameters.Add("@id", MySqlDbType.Int32).Value = id;
            db.openConnection();
            int result = command.ExecuteNonQuery();
            db.closeConnection();
            return result == 1;
        }

        public DataTable getDestytojus(MySqlCommand command)
        {
            command.Connection = db.getConnection;
            MySqlDataAdapter adapter = new MySqlDataAdapter(command);
            DataTable table = new DataTable();
            adapter.Fill(table);
            return table;
        }




    }
}
