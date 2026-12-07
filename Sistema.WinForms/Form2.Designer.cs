namespace Sistema
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            button1 = new Button();
            dataGridView1 = new DataGridView();
            comboBoxStudentas = new ComboBox();
            button2 = new Button();
            textBox1 = new TextBox();
            comboBoxDalykas = new ComboBox();
            comboBoxGrupes = new ComboBox();
            button3 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.LightSkyBlue;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button1.Location = new Point(33, 478);
            button1.Name = "button1";
            button1.Size = new Size(163, 50);
            button1.TabIndex = 0;
            button1.Text = "Atsijungti";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(33, 22);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(959, 370);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // comboBoxStudentas
            // 
            comboBoxStudentas.FormattingEnabled = true;
            comboBoxStudentas.Location = new Point(249, 419);
            comboBoxStudentas.Name = "comboBoxStudentas";
            comboBoxStudentas.Size = new Size(195, 28);
            comboBoxStudentas.TabIndex = 3;
            // 
            // button2
            // 
            button2.BackColor = Color.LightSkyBlue;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button2.Location = new Point(829, 408);
            button2.Name = "button2";
            button2.Size = new Size(163, 48);
            button2.TabIndex = 4;
            button2.Text = "Patvirtinti";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(698, 418);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 5;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // comboBoxDalykas
            // 
            comboBoxDalykas.FormattingEnabled = true;
            comboBoxDalykas.Location = new Point(463, 419);
            comboBoxDalykas.Name = "comboBoxDalykas";
            comboBoxDalykas.Size = new Size(195, 28);
            comboBoxDalykas.TabIndex = 6;
            // 
            // comboBoxGrupes
            // 
            comboBoxGrupes.FormattingEnabled = true;
            comboBoxGrupes.Location = new Point(33, 418);
            comboBoxGrupes.Name = "comboBoxGrupes";
            comboBoxGrupes.Size = new Size(195, 28);
            comboBoxGrupes.TabIndex = 7;
            comboBoxGrupes.SelectedIndexChanged += comboBoxGrupes_SelectedIndexChanged;
            // 
            // button3
            // 
            button3.BackColor = Color.LightSkyBlue;
            button3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button3.Location = new Point(829, 462);
            button3.Name = "button3";
            button3.Size = new Size(163, 48);
            button3.TabIndex = 8;
            button3.Text = "Ištrinti";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(1021, 553);
            Controls.Add(button3);
            Controls.Add(comboBoxGrupes);
            Controls.Add(comboBoxDalykas);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(comboBoxStudentas);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Name = "Form2";
            Text = "Destytojas";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private DataGridView dataGridView1;
        private ComboBox comboBox1;
        private ComboBox comboBoxStudentas;
        private Button button2;
        private TextBox textBox1;
        private ComboBox comboBoxDalykas;
        private ComboBox comboBoxGrupes;
        private Button button3;
    }
}