namespace WinFormsApp.MDIForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void mnuFormA_Click(object sender, EventArgs e)
        {
            Form f = Application.OpenForms["FormA"];
            if (f == null)
            {
                FormA fA = new FormA();
                fA.Name = "FormA";
                fA.MdiParent = this; // กำหนดให้แสดงผลภายใน Form หลัก
                fA.Show();
            }
            else
            {
                f.Activate();
                if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuFormB_Click(object sender, EventArgs e)
        {
            Form f = Application.OpenForms["FormB"];
            if (f == null)
            {
                FormB fB = new FormB();
                fB.Name = "FormB";
                fB.MdiParent = this; // เป็นหน้าต่างลูก (Child Form)
                fB.Show();
            }
            else
            {
                f.Activate();
                if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
            }
        }

        private void mnuFormC_Click(object sender, EventArgs e)
        {
            Form f = Application.OpenForms["FormC"];
            if (f == null)
            {
                FormC fC = new FormC();
                fC.Name = "FormC";
                fC.MdiParent = this;
                fC.Show();
            }
            else
            {
                f.Activate();
                if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
            }
        }
        private void mnuFormMaximized_Click(object sender, EventArgs e)
        {
           
        }

        private void Maximized_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }



        private void Minimized_Click(object sender, EventArgs e)
        {
            // สั่งให้ Form หลักพับเก็บลงไปที่ Taskbar
            this.WindowState = FormWindowState.Minimized;
        }

        private void Nomal_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CloseAll_Click(object sender, EventArgs e)
        {
            // วนลูปหาหน้าต่างลูกทั้งหมดที่อยู่ใน MdiChildren ของ Form นี้
            foreach (Form child in this.MdiChildren)
            {
                child.Close(); // สั่งปิดหน้าต่างลูก
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            // คำสั่งปิดโปรแกรมทั้งหมดและคืนทรัพยากรให้ระบบ
            Application.Exit();
        }

        private void Cascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void TileHorizontal_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void TileVertical_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }
    }
}
