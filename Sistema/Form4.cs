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
    public partial class Form4 : Form
    {
        private Prisijungimas pris;

        public Form4()
        {
            InitializeComponent();
        }

        private void pridėtiNaująStudentąToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PridetiStudenta pridetiStudenta = new PridetiStudenta();
            pridetiStudenta.Show(this);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 Form1 = new Form1();
            Form1.Show();
            this.Hide();
        }

        private void studentųSąrašasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            StudentList studentList = new StudentList();
            studentList.Show(this);
        }

        private void pridToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PridetiDestytoja pridetiDestytoja = new PridetiDestytoja();
            pridetiDestytoja.Show(this);
        }

        private void dėstitojųSąrašasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DestytojuSarasas destytojuSarasas = new DestytojuSarasas();
            destytojuSarasas.Show(this);
        }

        private void pridėtiGrupęToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PridetiGrupe pridetiGrupe = new PridetiGrupe();
            pridetiGrupe.Show(this);
        }

        private void grupiųSąrašasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GrupiuSarasas grupiuSarasas = new GrupiuSarasas();
            grupiuSarasas.Show(this);
        }

        private void dalykųSąrašasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DalykuSarasas dalykuSarasas = new DalykuSarasas();
            dalykuSarasas.Show(this);
        }

        private void ištrintiDalykąToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PridėtiDalykacs pridėtiDalykacs = new PridėtiDalykacs();
            pridėtiDalykacs.Show(this);
        }
    }
}
