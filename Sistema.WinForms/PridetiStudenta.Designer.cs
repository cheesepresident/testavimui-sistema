namespace Sistema
{
    partial class PridetiStudenta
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
            label1 = new Label();
            label2 = new Label();
            VardasTextBox = new TextBox();
            PavardeTextBox = new TextBox();
            ElPastasTextBox = new TextBox();
            label3 = new Label();
            button1 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label1.Location = new Point(121, 21);
            label1.Name = "label1";
            label1.Size = new Size(77, 28);
            label1.TabIndex = 0;
            label1.Text = "Vardas:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label2.Location = new Point(110, 67);
            label2.Name = "label2";
            label2.Size = new Size(88, 28);
            label2.TabIndex = 1;
            label2.Text = "Pavardė:";
            // 
            // VardasTextBox
            // 
            VardasTextBox.Location = new Point(199, 25);
            VardasTextBox.Name = "VardasTextBox";
            VardasTextBox.Size = new Size(225, 27);
            VardasTextBox.TabIndex = 2;
            VardasTextBox.TextChanged += VardasTextBox_TextChanged;
            // 
            // PavardeTextBox
            // 
            PavardeTextBox.Location = new Point(199, 71);
            PavardeTextBox.Name = "PavardeTextBox";
            PavardeTextBox.Size = new Size(225, 27);
            PavardeTextBox.TabIndex = 3;
            // 
            // ElPastasTextBox
            // 
            ElPastasTextBox.Location = new Point(199, 118);
            ElPastasTextBox.Name = "ElPastasTextBox";
            ElPastasTextBox.Size = new Size(225, 27);
            ElPastasTextBox.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label3.Location = new Point(12, 114);
            label3.Name = "label3";
            label3.Size = new Size(186, 28);
            label3.TabIndex = 5;
            label3.Text = "Elektroninis paštas:";
            // 
            // button1
            // 
            button1.BackColor = Color.LightSkyBlue;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button1.Location = new Point(237, 211);
            button1.Name = "button1";
            button1.Size = new Size(210, 57);
            button1.TabIndex = 6;
            button1.Text = "Pridėti";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.LightCoral;
            button2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button2.Location = new Point(12, 211);
            button2.Name = "button2";
            button2.Size = new Size(210, 57);
            button2.TabIndex = 7;
            button2.Text = "Atšaukti";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // PridetiStudenta
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(459, 290);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(ElPastasTextBox);
            Controls.Add(PavardeTextBox);
            Controls.Add(VardasTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "PridetiStudenta";
            Text = "PridetiStudenta";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox VardasTextBox;
        private TextBox PavardeTextBox;
        private TextBox ElPastasTextBox;
        private Label label3;
        private Button button1;
        private Button button2;
    }
}