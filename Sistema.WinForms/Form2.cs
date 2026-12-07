using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace Sistema
{
    public partial class Form2 : Form
    {
        MY_DB db = new MY_DB();
        Pazymys pazymys = new Pazymys();

        public Form2()
        {
            InitializeComponent();
            LoadGrupes();
            LoadDalykai();
            LoadStudentaiByGrupe();
            LoadPazymiai();

            comboBoxStudentas.SelectedIndexChanged += (s, e) => LoadPazymiai();
            comboBoxDalykas.SelectedIndexChanged += (s, e) => LoadPazymiai();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.ShowDialog();
            this.Hide();
        }

        private void comboBoxGrupes_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadStudentaiByGrupe();
            LoadPazymiai();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        // Iveda pazimius
        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBoxStudentas.SelectedValue == null || comboBoxDalykas.SelectedValue == null)
            {
                MessageBox.Show("Pasirink grupę, studentą ir dalyką.");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int paz))
            {
                MessageBox.Show("Įvesk teisingą pažymį (skaičių).");
                return;
            }

            int studentasId = Convert.ToInt32(comboBoxStudentas.SelectedValue);
            int dalykasId = Convert.ToInt32(comboBoxDalykas.SelectedValue);

            if (pazymys.InsertPazymys(studentasId, dalykasId, paz))
            {
                MessageBox.Show("Pažymys įrašytas.");
                LoadPazymiai();
                textBox1.Clear();
            }
            else
            {
                MessageBox.Show("Nepavyko įrašyti pažymio.");
            }
        }

        //istrina pazymi
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Pasirink pažymį iš lentelės.");
                return;
            }

            if (comboBoxStudentas.SelectedValue == null || comboBoxDalykas.SelectedValue == null)
            {
                MessageBox.Show("Pasirink studentą ir dalyką.");
                return;
            }

            int studentasId = Convert.ToInt32(comboBoxStudentas.SelectedValue);
            int dalykasId = Convert.ToInt32(comboBoxDalykas.SelectedValue);
            int paz = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Pažymys"].Value);

            if (MessageBox.Show("Ar tikrai ištrinti šį pažymį?", "Patvirtinimas",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (pazymys.DeletePazymys(studentasId, dalykasId, paz))
                {
                    MessageBox.Show("Pažymys ištrintas.");
                    LoadPazymiai();
                }
                else
                {
                    MessageBox.Show("Nepavyko ištrinti pažymio.");
                }
            }
        }


        private void LoadGrupes()
        {

            MySqlCommand cmd = new MySqlCommand(
                "SELECT `Grupė ID`, `Pavadinimas` FROM `grupė`", db.getConnection);

            MySqlDataAdapter ad = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            ad.Fill(table);

            comboBoxGrupes.DataSource = table;
            comboBoxGrupes.DisplayMember = "Pavadinimas";
            comboBoxGrupes.ValueMember = "Grupė ID";
        }


        private void LoadStudentaiByGrupe()
        {
            if (comboBoxGrupes.SelectedValue == null)
                return;

            int grupeId = Convert.ToInt32(comboBoxGrupes.SelectedValue);

            MySqlCommand cmd = new MySqlCommand(
                "SELECT s.`Studentas ID`, CONCAT(s.`Vardas`, ' ', s.`Pavardė`) AS PilnasVardas " +
                "FROM `studentas` s " +
                "INNER JOIN `grupė` g ON s.`Studentas ID` = g.`Studentas ID` " +
                "WHERE g.`Grupė ID` = @gid", db.getConnection);
            cmd.Parameters.Add("@gid", MySqlDbType.Int32).Value = grupeId;

            MySqlDataAdapter ad = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            ad.Fill(table);

            comboBoxStudentas.DataSource = table;
            comboBoxStudentas.DisplayMember = "PilnasVardas";
            comboBoxStudentas.ValueMember = "Studentas ID";
        }


        private void LoadDalykai()
        {
            MySqlCommand cmd = new MySqlCommand(
                "SELECT `Dalykas ID`, `Pavadinimas` FROM `dalykas`", db.getConnection);

            MySqlDataAdapter ad = new MySqlDataAdapter(cmd);
            DataTable table = new DataTable();
            ad.Fill(table);

            comboBoxDalykas.DataSource = table;
            comboBoxDalykas.DisplayMember = "Pavadinimas";
            comboBoxDalykas.ValueMember = "Dalykas ID";
        }


        private void LoadPazymiai()
        {
            if (comboBoxStudentas.SelectedValue == null || comboBoxDalykas.SelectedValue == null)
                return;

            int studentasId = Convert.ToInt32(comboBoxStudentas.SelectedValue);
            int dalykasId = Convert.ToInt32(comboBoxDalykas.SelectedValue);

            MySqlCommand cmd = new MySqlCommand(
                 "SELECT " +
    "  p.`Dėstytojo įvestas pažymys` AS `Pažymys`, " +
    "  d.`Pavadinimas` AS `Dalykas`, " +
    "  CONCAT(s.`Vardas`, ' ', s.`Pavardė`) AS `Studentas` " +
    "FROM `pažymys` p " +
    "INNER JOIN `studentas` s ON p.`Studentas ID` = s.`Studentas ID` " +
    "INNER JOIN `dalykas` d ON p.`Dalykas ID` = d.`Dalykas ID` " +
    "WHERE p.`Studentas ID` = @sid AND p.`Dalykas ID` = @did",
                db.getConnection);

            cmd.Parameters.Add("@sid", MySqlDbType.Int32).Value = studentasId;
            cmd.Parameters.Add("@did", MySqlDbType.Int32).Value = dalykasId;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.DataSource = pazymys.GetPazymiai(cmd);
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
