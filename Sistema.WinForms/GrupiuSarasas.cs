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
    // paveldejimas ir liskov nes paveldejimas tik is formos
    public partial class GrupiuSarasas : Form
    {
        public GrupiuSarasas()
        {
            InitializeComponent();
            LoadGrupesuSarasas();
            LoadStudentaiToCombo();
        }
        private void LoadGrupesuSarasas()
        {
            
            MySqlCommand command = new MySqlCommand("SELECT g.`Grupė ID` AS `Grupė ID`, g.`Pavadinimas` AS `Grupė`, CONCAT(s.`Vardas`, ' ', s.`Pavardė`) AS `Studentas` FROM `grupė` g LEFT JOIN `studentas` s ON g.`Studentas ID` = s.`Studentas ID`");

            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.DataSource = grupe.getGrupe(command);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            LoadGrupesuSarasas();
            LoadStudentaiToCombo();
        }

        Grupe grupe = new Grupe();
        Studentas studentas = new Studentas();

        private void button2_Click(object sender, EventArgs e)
        {
            // istrinti pasirinkta studenta
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int grupesId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Grupė ID"].Value);
                if (grupe.deleteGrupe(grupesId))
                {
                    MessageBox.Show("Grupė sėkmingai ištrinta.", "Ištrinti grupes", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadGrupesuSarasas(); // atnaujinti sarasa
                }
                else
                {
                    MessageBox.Show("Nepavyko ištrinti grupės.", "Ištrinti grupes", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Prašome pasirinkti grupės iš sąrašo.", "Ištrinti grupes", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void LoadStudentaiToCombo()
        {
            MySqlCommand cmd = new MySqlCommand("SELECT `Studentas ID`, CONCAT(`Vardas`, ' ', `Pavardė`) AS PilnasVardas FROM `studentas`");

            DataTable table = studentas.getStudentus(cmd);

            comboBoxStudentai.DataSource = table;
            comboBoxStudentai.DisplayMember = "PilnasVardas";
            comboBoxStudentai.ValueMember = "Studentas ID";
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pirmiausia pasirink grupę iš sąrašo.",
                    "Pridėti studentą", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxStudentai.SelectedValue == null)
            {
                MessageBox.Show("Pasirink studentą iš sąrašo.",
                    "Pridėti studentą", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // stulpelio pavadinimas tiksliai toks, kaip grįžta iš SELECT: "Grupė ID"
            int grupeId = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["Grupė ID"].Value);

            int studentasId = Convert.ToInt32(comboBoxStudentai.SelectedValue);

            MySqlCommand cmd = new MySqlCommand(
                "UPDATE `grupė` " +
                "SET `Studentas ID` = @studID " +
                "WHERE `Grupė ID` = @grupeID");

            cmd.Parameters.Add("@studID", MySqlDbType.Int32).Value = studentasId;
            cmd.Parameters.Add("@grupeID", MySqlDbType.Int32).Value = grupeId;

            if (grupe.updateGrupe(cmd))
            {
                MessageBox.Show("Studentas priskirtas grupei!", "Sėkmingai",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadGrupesuSarasas();  // atnaujinti lentelę
            }
            else
            {
                MessageBox.Show("Nepavyko priskirti studento.", "Klaida",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void comboBoxStudentai_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
