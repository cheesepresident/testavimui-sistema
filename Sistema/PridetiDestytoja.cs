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
    public partial class PridetiDestytoja : Form
    {
        public PridetiDestytoja()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //prideti destytojus
            Destytojas destytojas = new Destytojas();
            string vardas = VvardasTextBox.Text;
            string pavarde = PavardeTextBox.Text;
            string elpastas = ElPastasTextBox.Text;

            if (verify())
            {
                if (destytojas.insertDestytojas(vardas, pavarde, elpastas))
                {
                    MessageBox.Show("Naujas dėstytojas pridėtas", "Pridėti dėstytojus", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
                else
                {
                    MessageBox.Show("Nepavyko pridėti naujo dėstytojo", "Pridėti dėstytojusa", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Tušti langeliai", "Pridėti dėstytojus", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }

            // sukurti funkcija, kuri varify data
            bool verify()
            {
                if ((VvardasTextBox.Text.Trim() == "") ||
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
    }
}
