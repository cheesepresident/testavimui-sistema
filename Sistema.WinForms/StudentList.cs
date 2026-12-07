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
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
            LoadStudentList();
        }



        private void LoadStudentList()
        {
            // rodyti studentu sarasa
            MySqlCommand command = new MySqlCommand("SELECT * FROM `studentas`");
            dataGridView1.ReadOnly = true;
            dataGridView1.RowTemplate.Height = 50;
            dataGridView1.DataSource = studentas.getStudentas(command);
            dataGridView1.AllowUserToAddRows = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadStudentList();
        }

        Studentas studentas = new Studentas();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            // istrinti pasirinkta studenta
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int studentId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["Studentas ID"].Value);
                if (studentas.deleteStudentas(studentId))
                {
                    MessageBox.Show("Studentas sėkmingai ištrintas.", "Ištrinti studentą", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStudentList(); 
                }
                else
                {
                    MessageBox.Show("Nepavyko ištrinti studento.", "Ištrinti studentą", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Prašome pasirinkti studentą iš sąrašo.", "Ištrinti studentą", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

}