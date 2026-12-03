namespace Sistema
{
    partial class PridetiDestytoja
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
            label3 = new Label();
            this.ElPastasTextBox = new TextBox();
            this.PavardeTextBox = new TextBox();
            VvardasTextBox = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // button2
            // 
            button2.BackColor = Color.LightCoral;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button2.Location = new Point(19, 203);
            button2.Name = "button2";
            button2.Size = new Size(210, 57);
            button2.TabIndex = 15;
            button2.Text = "Atšaukti";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightSkyBlue;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button1.Location = new Point(244, 203);
            button1.Name = "button1";
            button1.Size = new Size(210, 57);
            button1.TabIndex = 14;
            button1.Text = "Pridėti";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label3.Location = new Point(19, 106);
            label3.Name = "label3";
            label3.Size = new Size(186, 28);
            label3.TabIndex = 13;
            label3.Text = "Elektroninis paštas:";
            // 
            // ElPpastasTextBox
            // 
            this.ElPastasTextBox.Location = new Point(206, 110);
            this.ElPastasTextBox.Name = "ElPpastasTextBox";
            this.ElPastasTextBox.Size = new Size(225, 27);
            this.ElPastasTextBox.TabIndex = 12;
            // 
            // PpavardeTextBox
            // 
            this.PavardeTextBox.Location = new Point(206, 63);
            this.PavardeTextBox.Name = "PpavardeTextBox";
            this.PavardeTextBox.Size = new Size(225, 27);
            this.PavardeTextBox.TabIndex = 11;
            // 
            // VvardasTextBox
            // 
            VvardasTextBox.Location = new Point(206, 17);
            VvardasTextBox.Name = "VvardasTextBox";
            VvardasTextBox.Size = new Size(225, 27);
            VvardasTextBox.TabIndex = 10;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label2.Location = new Point(117, 59);
            label2.Name = "label2";
            label2.Size = new Size(88, 28);
            label2.TabIndex = 9;
            label2.Text = "Pavardė:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label1.Location = new Point(128, 13);
            label1.Name = "label1";
            label1.Size = new Size(77, 28);
            label1.TabIndex = 8;
            label1.Text = "Vardas:";
            // 
            // PridetiDestytoja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(486, 316);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(this.ElPastasTextBox);
            Controls.Add(this.PavardeTextBox);
            Controls.Add(VvardasTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PridetiDestytoja";
            Text = "PridetiDestytoja";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button2;
        private Button button1;
        private Label label3;
        private TextBox ElPastasTextBox;
        private TextBox PavardeTextBox;
        private TextBox VvardasTextBox;
        private Label label2;
        private Label label1;
    }
}