using Microsoft.VisualBasic.ApplicationServices;
using Sistema;
using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;   
using System.Data;

namespace Sistema
{
    public partial class Form1 : Form

    {

        public Form1()
        {
            InitializeComponent();
        }

        private void PrisijungimoButton_Click(object sender, EventArgs e)
        {
            MY_DB db = new MY_DB();
            MySqlDataAdapter adapter = new MySqlDataAdapter();
            DataTable table = new DataTable();

            MySqlCommand command = new MySqlCommand(
                "SELECT `Prisijungimas ID`, `Vardas`, `Role` FROM `prisijungimas` WHERE `Vardas`=@usn AND `Slaptažodis`=@pass",
                db.getConnection);

            command.Parameters.Add("@usn", MySqlDbType.VarChar).Value = VardasTextBox.Text;
            command.Parameters.Add("@pass", MySqlDbType.VarChar).Value = SlaptazodisTextBox.Text;

            adapter.SelectCommand = command;
            adapter.Fill(table);

            if (table.Rows.Count > 0)
            {
                
                int prisijungimasId = Convert.ToInt32(table.Rows[0]["Prisijungimas ID"]);
                string vardas = table.Rows[0]["Vardas"].ToString();
                string role = table.Rows[0]["Role"].ToString();

                Prisijungimas prisijunges = new Prisijungimas(
                    prisijungimasId,
                    vardas,
                    role,
                    SlaptazodisTextBox.Text   
                );

                
                this.Hide();

                if (role == "Administratorius")
                {
                    Form4 form4 = new Form4();
                    form4.Show();
                }
                else if (role == "Destytojas")
                {
                    Form2 form2 = new Form2();
                    form2.Show();
                }
                else if (role == "Studentas")
                {
                    Form3 form3 = new Form3(prisijunges);
                    form3.Show();
                }
            }
            else
            {
                MessageBox.Show("Neteisingas vartotojo vardas arba slaptažodis", "Klaida",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        }
    }

