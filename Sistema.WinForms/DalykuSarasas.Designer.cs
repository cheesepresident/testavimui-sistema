namespace Sistema
{
    partial class DalykuSarasas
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
            button2 = new Button();
            button1 = new Button();
            dataGridView2 = new DataGridView();
            button3 = new Button();
            comboBoxDestytojai = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button2.Location = new Point(432, 375);
            button2.Name = "button2";
            button2.Size = new Size(157, 50);
            button2.TabIndex = 11;
            button2.Text = "Ištrinti";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            // 
            // button1
            // 
            button1.BackColor = Color.LightSkyBlue;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button1.Location = new Point(616, 375);
            button1.Name = "button1";
            button1.Size = new Size(157, 50);
            button1.TabIndex = 10;
            button1.Text = "Atnaujinti";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(12, 23);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.Size = new Size(761, 210);
            dataGridView2.TabIndex = 12;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick_1;
            // 
            // button3
            // 
            button3.BackColor = Color.LightSkyBlue;
            button3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button3.Location = new Point(12, 375);
            button3.Name = "button3";
            button3.Size = new Size(311, 47);
            button3.TabIndex = 13;
            button3.Text = "Pridėti dėstytojų prie dalyko";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // comboBoxDestytojai
            // 
            comboBoxDestytojai.FormattingEnabled = true;
            comboBoxDestytojai.Location = new Point(12, 239);
            comboBoxDestytojai.Name = "comboBoxDestytojai";
            comboBoxDestytojai.Size = new Size(240, 28);
            comboBoxDestytojai.TabIndex = 14;
            comboBoxDestytojai.SelectedIndexChanged += comboBoxDestytojai_SelectedIndexChanged_1;
            // 
            // DalykuSarasas
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBoxDestytojai);
            Controls.Add(button3);
            Controls.Add(dataGridView2);
            Controls.Add(button2);
            Controls.Add(button1);
            Name = "DalykuSarasas";
            Text = "DalykuSarasas";
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button button2;
        private Button button1;
        private DataGridView dataGridView1;
        private DataGridView dataGridView2;
        private Button button3;
        private ComboBox comboBoxDestytojai;
    }
}