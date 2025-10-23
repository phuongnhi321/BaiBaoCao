using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        

        private void sảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach(Form f in this.MdiChildren)
            {
                if(f.Name == "frmSanPham")
                {
                    f.Activate();
                    return;
                }
            }
            frmSanPham fSanPham = new frmSanPham();
            fSanPham.MdiParent = this; //this là form frmMain
            fSanPham.Show () ;
        }

        private void kHÁCHHÀNGToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == "frmKhachHang")
                {
                    f.Activate();
                    return;
                }
            }
            frmKhachHang fKhachHang = new frmKhachHang();
            fKhachHang.MdiParent = this; // 'this' là form frmMain
            fKhachHang.Show();
        }

        private void nhânViênToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == "frmNhanVien")
                {
                    f.Activate();
                    return;
                }
            }
            frmNhanVien fNhanVien = new frmNhanVien();
            fNhanVien.MdiParent = this; // 'this' là form frmMain
            fNhanVien.Show();
        }

        private void đơnHàngToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == "frmDonHang")
                {
                    f.Activate();
                    return;
                }
            }
            frmDonHang fDonHang = new frmDonHang();
            fDonHang.MdiParent = this; // 'this' là form frmMain
            fDonHang.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == "frmSanPham")
                {
                    f.Activate();
                    return;
                }
            }
            frmSanPham fSanPham = new frmSanPham();
            fSanPham.MdiParent = this; //this là form frmMain
            fSanPham.Show();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == "frmDonHang")
                {
                    f.Activate();
                    return;
                }
            }
            frmDonHang fDonHang = new frmDonHang();
            fDonHang.MdiParent = this; // 'this' là form frmMain
            fDonHang.Show();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == "frmNhanVien")
                {
                    f.Activate();
                    return;
                }
            }
            frmNhanVien fNhanVien = new frmNhanVien();
            fNhanVien.MdiParent = this; // 'this' là form frmMain
            fNhanVien.Show();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == "frmKhachHang")
                {
                    f.Activate();
                    return;
                }
            }
            frmKhachHang fKhachHang = new frmKhachHang();
            fKhachHang.MdiParent = this; // 'this' là form frmMain
            fKhachHang.Show();
        }
    }
    
}
