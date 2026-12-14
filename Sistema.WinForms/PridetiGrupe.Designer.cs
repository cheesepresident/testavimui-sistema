namespace Sistema
{
    partial class PridetiGrupe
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
            label1 = new Label();
            textBox1 = new TextBox();
            button2 = new Button();
            label2 = new Label();
            comboBoxStudentai = new ComboBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = Color.LightSkyBlue;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button1.Location = new Point(229, 166);
            button1.Name = "button1";
            button1.Size = new Size(210, 57);
            button1.TabIndex = 16;
            button1.Text = "Pridėti";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 186);
            label1.Location = new Point(21, 64);
            label1.Name = "label1";
            label1.Size = new Size(193, 28);
            label1.TabIndex = 18;
            label1.Text = "Grupės pavadinimas:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(229, 68);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(195, 27);
            textBox1.TabIndex = 19;
            // 
            // button2
            // 
            button2.BackColor = Color.Red;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button2.Location = new Point(4, 166);
            button2.Name = "button2";
            button2.Size = new Size(210, 57);
            button2.TabIndex = 20;
            button2.Text = "Atšaukti";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click_1;
            //
            // label2
            //
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 186);
            label2.Location = new Point(21, 112);
            label2.Name = "label2";
            label2.Size = new Size(80, 28);
            label2.TabIndex = 21;
            label2.Text = "Studentas:";
            //
            // comboBoxStudentai
            //
            comboBoxStudentai.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStudentai.FormattingEnabled = true;
            comboBoxStudentai.Location = new Point(229, 112);
            comboBoxStudentai.Name = "comboBoxStudentai";
            comboBoxStudentai.Size = new Size(195, 28);
            comboBoxStudentai.TabIndex = 22;
            //
            // PridetiGrupe
            //
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(451, 242);
            Controls.Add(comboBoxStudentai);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "PridetiGrupe";
            Text = "PridetiGrupe";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button1;
        private Label label1;
        private TextBox textBox1;
        private Button button2;
        private Label label2;
        private ComboBox comboBoxStudentai;
    }
}