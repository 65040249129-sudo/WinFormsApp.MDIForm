namespace WinFormsApp.MDIForm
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
            menuStrip1 = new MenuStrip();
            mnuFormMaximized = new ToolStripMenuItem();
            Maximized = new ToolStripMenuItem();
            Minimized = new ToolStripMenuItem();
            Nomal = new ToolStripMenuItem();
            Close = new ToolStripMenuItem();
            CloseAll = new ToolStripMenuItem();
            Exit = new ToolStripMenuItem();
            mnuFormA = new ToolStripMenuItem();
            mnuFormB = new ToolStripMenuItem();
            mnuFormC = new ToolStripMenuItem();
            จดเรยงFormToolStripMenuItem = new ToolStripMenuItem();
            Cascade = new ToolStripMenuItem();
            TileHorizontal = new ToolStripMenuItem();
            TileVertical = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuFormMaximized, mnuFormA, mnuFormB, mnuFormC, จดเรยงFormToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuFormMaximized
            // 
            mnuFormMaximized.DropDownItems.AddRange(new ToolStripItem[] { Maximized, Minimized, Nomal, Close, CloseAll, Exit });
            mnuFormMaximized.Name = "mnuFormMaximized";
            mnuFormMaximized.ShowShortcutKeys = false;
            mnuFormMaximized.Size = new Size(61, 24);
            mnuFormMaximized.Text = "Form ";
            mnuFormMaximized.Click += mnuFormMaximized_Click;
            // 
            // Maximized
            // 
            Maximized.Name = "Maximized";
            Maximized.Size = new Size(265, 26);
            Maximized.Text = "ขยาย (Maximized)";
            Maximized.Click += Maximized_Click;
            // 
            // Minimized
            // 
            Minimized.Name = "Minimized";
            Minimized.Size = new Size(265, 26);
            Minimized.Text = "ย่อ (Minimized)";
            Minimized.Click += Minimized_Click;
            // 
            // Nomal
            // 
            Nomal.Name = "Nomal";
            Nomal.Size = new Size(265, 26);
            Nomal.Text = "ปรับเป็นปกติ (Nomal)";
            Nomal.Click += Nomal_Click;
            // 
            // Close
            // 
            Close.Name = "Close";
            Close.Size = new Size(265, 26);
            Close.Text = "ปิด Form (Close)";
            Close.Click += Close_Click;
            // 
            // CloseAll
            // 
            CloseAll.Name = "CloseAll";
            CloseAll.Size = new Size(265, 26);
            CloseAll.Text = "ปิด Form ทั้งหมด (Close All)";
            CloseAll.Click += CloseAll_Click;
            // 
            // Exit
            // 
            Exit.Name = "Exit";
            Exit.Size = new Size(265, 26);
            Exit.Text = "ปิดโปรแกรม (Exit)";
            Exit.Click += Exit_Click;
            // 
            // mnuFormA
            // 
            mnuFormA.Name = "mnuFormA";
            mnuFormA.Size = new Size(97, 24);
            mnuFormA.Text = "เปิด Form A";
            mnuFormA.Click += mnuFormA_Click;
            // 
            // mnuFormB
            // 
            mnuFormB.Name = "mnuFormB";
            mnuFormB.Size = new Size(96, 24);
            mnuFormB.Text = "เปิด Form B";
            mnuFormB.Click += mnuFormB_Click;
            // 
            // mnuFormC
            // 
            mnuFormC.Name = "mnuFormC";
            mnuFormC.Size = new Size(96, 24);
            mnuFormC.Text = "เปิด Form C";
            mnuFormC.Click += mnuFormC_Click;
            // 
            // จดเรยงFormToolStripMenuItem
            // 
            จดเรยงFormToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { Cascade, TileHorizontal, TileVertical });
            จดเรยงFormToolStripMenuItem.Name = "จดเรยงFormToolStripMenuItem";
            จดเรยงFormToolStripMenuItem.Size = new Size(102, 24);
            จดเรยงFormToolStripMenuItem.Text = "จัดเรียง Form";
            // 
            // Cascade
            // 
            Cascade.Name = "Cascade";
            Cascade.Size = new Size(265, 26);
            Cascade.Text = "เรียงแบบ Cascade";
            Cascade.Click += Cascade_Click;
            // 
            // TileHorizontal
            // 
            TileHorizontal.Name = "TileHorizontal";
            TileHorizontal.Size = new Size(265, 26);
            TileHorizontal.Text = "เรียงแบบนอน TileHorizontal";
            TileHorizontal.Click += TileHorizontal_Click;
            // 
            // TileVertical
            // 
            TileVertical.Name = "TileVertical";
            TileVertical.Size = new Size(265, 26);
            TileVertical.Text = "เรียงแบบแนวตั้ง TileVertical";
            TileVertical.Click += TileVertical_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "ทดสอบระบบ";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem mnuFormMaximized;
        private ToolStripMenuItem mnuFormA;
        private ToolStripMenuItem mnuFormB;
        private ToolStripMenuItem mnuFormC;
        private ToolStripMenuItem Maximized;
        private ToolStripMenuItem จดเรยงFormToolStripMenuItem;
        private ToolStripMenuItem Minimized;
        private ToolStripMenuItem Nomal;
        private ToolStripMenuItem Close;
        private ToolStripMenuItem CloseAll;
        private ToolStripMenuItem Exit;
        private ToolStripMenuItem Cascade;
        private ToolStripMenuItem TileHorizontal;
        private ToolStripMenuItem TileVertical;
    }
}
