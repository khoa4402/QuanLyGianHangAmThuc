using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace QuanLyGianHangAmThuc 
{
    public partial class Form1 : Form
    {
        MonAnBUS monAnBUS = new MonAnBUS();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvMonAn.DataSource = monAnBUS.LayDanhSach();
        }
    }
}