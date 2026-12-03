using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;


namespace Sistema
{

    public class Prisijungimas
    {
        public int PrisijungimasID { get; set; }
        public string Vardas { get; set; }
        public string Slaptazodis { get; set; }
        public string Role { get; set; }   // "Studentas", "Destytojas", "Administratorius"

        public Prisijungimas(int id, string vardas, string slaptazodis, string role)
        {
            PrisijungimasID = id;
            Vardas = vardas;
            Slaptazodis = slaptazodis;
            Role = role;
        }
    }
}


