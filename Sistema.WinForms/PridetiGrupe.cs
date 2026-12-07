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
    public partial class PridetiGrupe : Form
    {
        public PridetiGrupe()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // prideti nauja grupe
            Grupe grupe = new Grupe();
            string grupespavadinimas = textBox1.Text;
           ;

            if (verify())
            {
                if (grupe.insertGrupe(grupespavadinimas))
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
                if ((textBox1.Text.Trim() == "") )
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Close();
        }
    }
}
