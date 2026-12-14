using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Sistema
{
    public partial class PridetiGrupe : Form
    {
        public PridetiGrupe()
        {
            InitializeComponent();
            LoadStudentaiToCombo();
        }

        private void LoadStudentaiToCombo()
        {
            MySqlCommand command = new MySqlCommand(
                "SELECT `Studentas ID`, CONCAT(`Vardas`, ' ', `Pavardė`) AS PilnasVardas FROM `studentas`");
            DataTable table = new Studentas().getStudentus(command);

            comboBoxStudentai.DataSource = table;
            comboBoxStudentai.DisplayMember = "PilnasVardas";
            comboBoxStudentai.ValueMember = "Studentas ID";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // prideti nauja grupe
            Grupe grupe = new Grupe();
            string grupespavadinimas = textBox1.Text;
           ;

            if (verify())
            {
                int studentoID = Convert.ToInt32(comboBoxStudentai.SelectedValue);
                if (grupe.insertGrupe(grupespavadinimas, studentoID))
                {
                    MessageBox.Show("Naujas grupė pridėtas", "Pridėti grupę", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Nepavyko pridėti naujo grupės", "Pridėti grupę", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Tušti langeliai", "Pridėti grupę", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            // sukurti funkcija, kuri varify data
            bool verify()
            {
                return textBox1.Text.Trim() != "" &&
                    comboBoxStudentai.SelectedValue != null;
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
