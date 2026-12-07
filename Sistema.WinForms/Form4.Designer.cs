namespace Sistema
{
    partial class Form4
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
            studentasToolStripMenuItem = new ToolStripMenuItem();
            pridėtiNaująStudentąToolStripMenuItem = new ToolStripMenuItem();
            studentųSąrašasToolStripMenuItem = new ToolStripMenuItem();
            destytojasToolStripMenuItem = new ToolStripMenuItem();
            pridToolStripMenuItem = new ToolStripMenuItem();
            dėstitojųSąrašasToolStripMenuItem = new ToolStripMenuItem();
            grupesToolStripMenuItem = new ToolStripMenuItem();
            pridėtiGrupęToolStripMenuItem = new ToolStripMenuItem();
            grupiųSąrašasToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1 = new MenuStrip();
            dalykaiToolStripMenuItem = new ToolStripMenuItem();
            ištrintiDalykąToolStripMenuItem = new ToolStripMenuItem();
            dalykųSąrašasToolStripMenuItem = new ToolStripMenuItem();
            button1 = new Button();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // studentasToolStripMenuItem
            // 
            studentasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pridėtiNaująStudentąToolStripMenuItem, studentųSąrašasToolStripMenuItem });
            studentasToolStripMenuItem.Name = "studentasToolStripMenuItem";
            studentasToolStripMenuItem.Size = new Size(135, 32);
            studentasToolStripMenuItem.Text = "STUDENTAS";
            // 
            // pridėtiNaująStudentąToolStripMenuItem
            // 
            pridėtiNaująStudentąToolStripMenuItem.BackColor = Color.Plum;
            pridėtiNaująStudentąToolStripMenuItem.Name = "pridėtiNaująStudentąToolStripMenuItem";
            pridėtiNaująStudentąToolStripMenuItem.Size = new Size(298, 32);
            pridėtiNaująStudentąToolStripMenuItem.Text = "Pridėti naują studentą";
            pridėtiNaująStudentąToolStripMenuItem.Click += pridėtiNaująStudentąToolStripMenuItem_Click;
            // 
            // studentųSąrašasToolStripMenuItem
            // 
            studentųSąrašasToolStripMenuItem.BackColor = Color.Plum;
            studentųSąrašasToolStripMenuItem.Name = "studentųSąrašasToolStripMenuItem";
            studentųSąrašasToolStripMenuItem.Size = new Size(298, 32);
            studentųSąrašasToolStripMenuItem.Text = "Studentų sąrašas";
            studentųSąrašasToolStripMenuItem.Click += studentųSąrašasToolStripMenuItem_Click;
            // 
            // destytojasToolStripMenuItem
            // 
            destytojasToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pridToolStripMenuItem, dėstitojųSąrašasToolStripMenuItem });
            destytojasToolStripMenuItem.Name = "destytojasToolStripMenuItem";
            destytojasToolStripMenuItem.Size = new Size(141, 32);
            destytojasToolStripMenuItem.Text = "DESTYTOJAS";
            // 
            // pridToolStripMenuItem
            // 
            pridToolStripMenuItem.BackColor = Color.Plum;
            pridToolStripMenuItem.Name = "pridToolStripMenuItem";
            pridToolStripMenuItem.Size = new Size(323, 32);
            pridToolStripMenuItem.Text = "Pridėti naujus dėstytojus";
            pridToolStripMenuItem.Click += pridToolStripMenuItem_Click;
            // 
            // dėstitojųSąrašasToolStripMenuItem
            // 
            dėstitojųSąrašasToolStripMenuItem.BackColor = Color.Plum;
            dėstitojųSąrašasToolStripMenuItem.Name = "dėstitojųSąrašasToolStripMenuItem";
            dėstitojųSąrašasToolStripMenuItem.Size = new Size(323, 32);
            dėstitojųSąrašasToolStripMenuItem.Text = "Dėstitojų sąrašas";
            dėstitojųSąrašasToolStripMenuItem.Click += dėstitojųSąrašasToolStripMenuItem_Click;
            // 
            // grupesToolStripMenuItem
            // 
            grupesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { pridėtiGrupęToolStripMenuItem, grupiųSąrašasToolStripMenuItem });
            grupesToolStripMenuItem.Name = "grupesToolStripMenuItem";
            grupesToolStripMenuItem.Size = new Size(99, 32);
            grupesToolStripMenuItem.Text = "GRUPES";
            // 
            // pridėtiGrupęToolStripMenuItem
            // 
            pridėtiGrupęToolStripMenuItem.BackColor = Color.Plum;
            pridėtiGrupęToolStripMenuItem.Name = "pridėtiGrupęToolStripMenuItem";
            pridėtiGrupęToolStripMenuItem.Size = new Size(230, 32);
            pridėtiGrupęToolStripMenuItem.Text = "Pridėti grupę";
            pridėtiGrupęToolStripMenuItem.Click += pridėtiGrupęToolStripMenuItem_Click;
            // 
            // grupiųSąrašasToolStripMenuItem
            // 
            grupiųSąrašasToolStripMenuItem.BackColor = Color.Plum;
            grupiųSąrašasToolStripMenuItem.Name = "grupiųSąrašasToolStripMenuItem";
            grupiųSąrašasToolStripMenuItem.Size = new Size(230, 32);
            grupiųSąrašasToolStripMenuItem.Text = "Grupių sąrašas";
            grupiųSąrašasToolStripMenuItem.Click += grupiųSąrašasToolStripMenuItem_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { studentasToolStripMenuItem, destytojasToolStripMenuItem, grupesToolStripMenuItem, dalykaiToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1002, 36);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // dalykaiToolStripMenuItem
            // 
            dalykaiToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ištrintiDalykąToolStripMenuItem, dalykųSąrašasToolStripMenuItem });
            dalykaiToolStripMenuItem.Name = "dalykaiToolStripMenuItem";
            dalykaiToolStripMenuItem.Size = new Size(110, 32);
            dalykaiToolStripMenuItem.Text = "DALYKAS";
            // 
            // ištrintiDalykąToolStripMenuItem
            // 
            ištrintiDalykąToolStripMenuItem.BackColor = Color.Plum;
            ištrintiDalykąToolStripMenuItem.Name = "ištrintiDalykąToolStripMenuItem";
            ištrintiDalykąToolStripMenuItem.Size = new Size(329, 32);
            ištrintiDalykąToolStripMenuItem.Text = "Pridėti dalyką";
            ištrintiDalykąToolStripMenuItem.Click += ištrintiDalykąToolStripMenuItem_Click;
            // 
            // dalykųSąrašasToolStripMenuItem
            // 
            dalykųSąrašasToolStripMenuItem.BackColor = Color.Plum;
            dalykųSąrašasToolStripMenuItem.Name = "dalykųSąrašasToolStripMenuItem";
            dalykųSąrašasToolStripMenuItem.Size = new Size(329, 32);
            dalykųSąrašasToolStripMenuItem.Text = "Dalykų sąrašas";
            dalykųSąrašasToolStripMenuItem.Click += dalykųSąrašasToolStripMenuItem_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.LightSkyBlue;
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 186);
            button1.Location = new Point(803, 509);
            button1.Name = "button1";
            button1.Size = new Size(173, 54);
            button1.TabIndex = 1;
            button1.Text = "Atsijungti";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Form4
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Thistle;
            ClientSize = new Size(1002, 586);
            Controls.Add(button1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form4";
            Text = "Administratorius";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ToolStripMenuItem studentasToolStripMenuItem;
        private ToolStripMenuItem pridėtiNaująStudentąToolStripMenuItem;
        private ToolStripMenuItem studentųSąrašasToolStripMenuItem;
        private ToolStripMenuItem destytojasToolStripMenuItem;
        private ToolStripMenuItem grupesToolStripMenuItem;
        private MenuStrip menuStrip1;
        private Button button1;
        private ToolStripMenuItem pridToolStripMenuItem;
        private ToolStripMenuItem dėstitojųSąrašasToolStripMenuItem;
        private ToolStripMenuItem pridėtiGrupęToolStripMenuItem;
        private ToolStripMenuItem grupiųSąrašasToolStripMenuItem;
        private ToolStripMenuItem dalykaiToolStripMenuItem;
        private ToolStripMenuItem ištrintiDalykąToolStripMenuItem;
        private ToolStripMenuItem dalykųSąrašasToolStripMenuItem;
    }
}