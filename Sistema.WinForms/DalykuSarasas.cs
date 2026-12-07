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
    public partial class DalykuSarasas : Form
    {
        public DalykuSarasas()
        {
            InitializeComponent();
            LoadDalykuSarasas();
            LoadDestytojaiToCombo();
        }
        private void LoadDalykuSarasas()
        {
            //Yra Single Responsibility Principle nes rodo langa, lenteles ir tt nes UI aksakomybe
            //Ir formuoja sql uzklausas, pildo parametrus ir kviecia db metodus
            // rodyti daluku sarasa
            MySqlCommand command = new MySqlCommand("SELECT d.`Dalykas ID` AS ID, d.`Pavadinimas` AS Dalykas, CONCAT(ds.`Vardas`, ' ', ds.`Pavardė`) AS Dėstytojas FROM `dalykas` d LEFT JOIN `dėstytojas` ds ON d.`Dėstytojas ID` = ds.`Dėstytojas ID`");
            dataGridView2.ReadOnly = true;
            dataGridView2.RowTemplate.Height = 50;
            dataGridView2.DataSource = dalykas.getDalyka(command);
            dataGridView2.AllowUserToAddRows = false;

        }
        // egzistuoja inkapsuliacija nes naudoja atskiras klases ir formos turi savo laikus
        Dalykas dalykas = new Dalykas();
        Destytojas destytojas = new Destytojas();

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void comboBoxDestytojai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            LoadDalykuSarasas();
            LoadDestytojaiToCombo();


            button2.Click += button2_Click_1;
            button1.Click += button1_Click_1;
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // istrinti pasirinkta dalyka
            if (dataGridView2.SelectedRows.Count > 0)
            {
                int dalykasId = Convert.ToInt32(dataGridView2.SelectedRows[0].Cells["ID"].Value);
                if (dalykas.deleteDalyka(dalykasId))
                {
                    MessageBox.Show("Dalykas sėkmingai ištrintas.", "Ištrinti dalyką", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDalykuSarasas(); // atnaujinti sarasa
                }
                else
                {
                    MessageBox.Show("Nepavyko ištrinti dalyko.", "Ištrinti dalyką", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Prašome pasirinkti dalykus iš sąrašo.", "Ištrinti dalyką", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

            if (dataGridView2.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pirmiausia pasirink dalyką iš sąrašo.",
                    "Priskirti dėstytoją", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxDestytojai.SelectedValue == null)
            {
                MessageBox.Show("Pasirink dėstytoją iš sąrašo.",
                    "Priskirti dėstytoją", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

          
            int dalykasId = Convert.ToInt32(
                dataGridView2.SelectedRows[0].Cells["ID"].Value);

            int destytojasId = Convert.ToInt32(comboBoxDestytojai.SelectedValue);

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE `dalykas` " +
                "SET `Dėstytojas ID` = @destID " +
                "WHERE `Dalykas ID` = @dalykasID");

            cmd.Parameters.Add("@destID", MySqlDbType.Int32).Value = destytojasId;
            cmd.Parameters.Add("@dalykasID", MySqlDbType.Int32).Value = dalykasId;

            if (dalykas.updateDalyka(cmd))
            {
                MessageBox.Show("Dėstytojas priskirtas!", "Sėkmingai",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDalykuSarasas();
            }
            else
            {
                MessageBox.Show("Nepavyko priskirti dėstytojo.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void LoadDestytojaiToCombo()
        {
            MySqlCommand cmd = new MySqlCommand(
                "SELECT `Dėstytojas ID`, CONCAT(`Vardas`, ' ', `Pavardė`) AS PilnasVardas FROM `dėstytojas`");

            DataTable table = destytojas.getDestytojus(cmd);

            comboBoxDestytojai.DataSource = table;
            comboBoxDestytojai.DisplayMember = "PilnasVardas";
            comboBoxDestytojai.ValueMember = "Dėstytojas ID";
        }

        private void comboBoxDestytojai_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}

