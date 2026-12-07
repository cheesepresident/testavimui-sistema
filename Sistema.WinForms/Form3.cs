using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema
{
    public partial class Form3 : Form

    {

        private Prisijungimas pris;
        public Form3(Prisijungimas prisijungimas)
        {
            InitializeComponent();
            this.pris = prisijungimas;
            LoadPazymiai();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        MY_DB db = new MY_DB();

        private void LoadPazymiai()
        {
            if (pris == null)
            {
                MessageBox.Show("Prisijungęs vartotojas nenustatytas");
                return;
            }

            int loginId = pris.PrisijungimasID;

            MySqlConnection conn = db.getConnection;
            MySqlCommand cmd = new MySqlCommand(
               "SELECT p.`Pažymys ID` AS ID, p.`Dėstytojo įvestas pažymys` AS Pazymys, d.Pavadinimas AS Dalykas, CONCAT(de.Vardas, ' ', de.Pavardė) AS Dėstytojas FROM `pažymys` p JOIN `dalykas` d ON p.`Dalykas ID` = d.`Dalykas ID` LEFT JOIN `dėstytojas` de ON d.`Dėstytojas ID` = de.`Dėstytojas ID` JOIN `studentas` s ON s.`Studentas ID` = p.`Studentas ID` WHERE s.`Prisijungimas ID` = @loginId",conn);

            cmd.Parameters.Add("@loginId", MySqlDbType.Int32).Value = loginId;

            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            adapter.Fill(table);

            dataGridView1.DataSource = table;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
        }

        //Mygtukas, kuris parodo pazymius
        private void button2_Click(object sender, EventArgs e)
        {
            LoadPazymiai();
        }
    }
}
