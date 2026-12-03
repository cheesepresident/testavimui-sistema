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
    public partial class DestytojuSarasas : Form
    {
        public DestytojuSarasas()
        {
            InitializeComponent();
            LoadDestytojuSarasas();
        }

        private void LoadDestytojuSarasas()
        {
            // rodyti destytoju sarasa
            MySqlCommand command = new MySqlCommand("SELECT * FROM `dėstytojas`");
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.DataSource = destytojas.getDestytojas(command);
            dataGridView1.AllowUserToAddRows = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadDestytojuSarasas();
        }

        Destytojas destytojas = new Destytojas();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // istrinti pasirinkta studenta
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int destytojoId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Dėstytojas ID"].Value);
                if (destytojas.deleteDestytojas(destytojoId))
                {
                    MessageBox.Show("Dėstytojas sėkmingai ištrintas.", "Ištrinti dėstytojus", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDestytojuSarasas(); // atnaujinti sarasa
                }
                else
                {
                    MessageBox.Show("Nepavyko ištrinti dėstytojo.", "Ištrinti dėstytojus", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Prašome pasirinkti dėstytojus iš sąrašo.", "Ištrinti dėstytojus", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

      
    }
}
