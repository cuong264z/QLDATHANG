using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLDatHang
{
    public partial class frmdathang : Form
    {
        public frmdathang()
        {
            InitializeComponent();
        }
        private void labSDT_Click_1(object sender, EventArgs e)
        {
            XuatThongTin();
        }

        private void txtKH_TextChanged(object sender, EventArgs e)
        {
            XuatThongTin();
        }

        private void cbbThanhToan_SelectedIndexChanged(object sender, EventArgs e)
        {
            XuatThongTin();
        }

        private void listBSanPham_SelectedIndexChanged(object sender, EventArgs e)
        {
            XuatThongTin();
        }

        private void XuatThongTin()
        {
            string HoTen = txtKH.Text;
            string SDT = txtSDT.Text;
            string ThanhToan = "";
            if (cbbThanhToan.SelectedItem != null)
                ThanhToan = cbbThanhToan.SelectedItem.ToString();
            // Gom sản phẩm
            string sanPhamDaChon = "";
            foreach (object sp in listBSanPham.SelectedItems)
            {
                sanPhamDaChon += "- " + sp.ToString() + Environment.NewLine;
            }
            // Xuất thông tin vào TextBox
            txtXuatTT.Text = "Thông tin đặt hàng" + Environment.NewLine +
                "Khách hàng: " + HoTen + Environment.NewLine +
                "Điện thoại: " + SDT + Environment.NewLine +
                "Sản phẩm đã chọn:" + Environment.NewLine +
                sanPhamDaChon +
                "Thanh toán: " + ThanhToan;
        }
        private void buttDH_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Đặt hàng thành công!" + Environment.NewLine + txtXuatTT.Text, "Thông báo");
        }
    }
}
