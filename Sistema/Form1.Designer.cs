
namespace Sistema
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label4 = new Label();
            label2 = new Label();
            label1 = new Label();
            SlaptazodisTextBox = new TextBox();
            VardasTextBox = new TextBox();
            PrisijungimoButton = new Button();
            SuspendLayout();
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label4.Location = new Point(263, 43);
            label4.Name = "label4";
            label4.Size = new Size(469, 41);
            label4.TabIndex = 14;
            label4.Text = "Akademinė Informacinė sistema";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label2.Location = new Point(248, 245);
            label2.Name = "label2";
            label2.Size = new Size(125, 28);
            label2.TabIndex = 19;
            label2.Text = "Slaptažodis :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            label1.Location = new Point(290, 172);
            label1.Name = "label1";
            label1.Size = new Size(83, 28);
            label1.TabIndex = 18;
            label1.Text = "Vardas :";
            // 
            // SlaptazodisTextBox
            // 
            SlaptazodisTextBox.Location = new Point(379, 245);
            SlaptazodisTextBox.Name = "SlaptazodisTextBox";
            SlaptazodisTextBox.Size = new Size(217, 27);
            SlaptazodisTextBox.TabIndex = 16;
            SlaptazodisTextBox.UseSystemPasswordChar = true;
            // 
            // VardasTextBox
            // 
            VardasTextBox.Location = new Point(379, 176);
            VardasTextBox.Name = "VardasTextBox";
            VardasTextBox.Size = new Size(217, 27);
            VardasTextBox.TabIndex = 15;
            // 
            // PrisijungimoButton
            // 
            PrisijungimoButton.BackColor = Color.LightSkyBlue;
            PrisijungimoButton.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 186);
            PrisijungimoButton.Location = new Point(379, 299);
            PrisijungimoButton.Name = "PrisijungimoButton";
            PrisijungimoButton.Size = new Size(217, 38);
            PrisijungimoButton.TabIndex = 17;
            PrisijungimoButton.Text = "Prisijungti";
            PrisijungimoButton.UseVisualStyleBackColor = false;
            PrisijungimoButton.Click += PrisijungimoButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.Thistle;
            BackgroundImageLayout = ImageLayout.Center;
            ClientSize = new Size(933, 506);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(SlaptazodisTextBox);
            Controls.Add(VardasTextBox);
            Controls.Add(PrisijungimoButton);
            Controls.Add(label4);
            Name = "Form1";
            Text = "AIS";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label4;
        private Label label2;
        private Label label1;
        private TextBox SlaptazodisTextBox;
        private TextBox VardasTextBox;
        private Button PrisijungimoButton;
        private EventHandler SlaptazodisTextBox_TextChanged;
        private EventHandler VardasTextBox_TextChanged;
    }
}
