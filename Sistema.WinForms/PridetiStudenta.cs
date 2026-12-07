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
    public partial class PridetiStudenta : Form
    {
        public PridetiStudenta()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Atsaukti mygtukas
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // prideti nauja studenta
            Studentas studentas = new Studentas();
            string vardas = VardasTextBox.Text;
            string pavarde = PavardeTextBox.Text;
            string elpastas = ElPastasTextBox.Text;

            if (verify())
            {
                if (studentas.insertStudentas(vardas, pavarde, elpastas))
                {
                    MessageBox.Show("Naujas studentas pridėtas", "Pridėti studentą", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Nepavyko pridėti naujo studento", "Pridėti studenta", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Tušti langeliai", "Pridėti studenta", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            // sukurti funkcija, kuri varify data
            bool verify()
            {
                if ((VardasTextBox.Text.Trim() == "") ||
                    (PavardeTextBox.Text.Trim() == "") ||
                    (ElPastasTextBox.Text.Trim() == ""))
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }

        }

        private void VardasTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
