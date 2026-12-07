namespace Bai02
{
    public partial class Form1 : Form
    {

        List<SinhVien> danhSachSV = new List<SinhVien>();

        public Form1()
        {
            InitializeComponent();
        }

            private void HienThi()
        {
            dgvKetQua.DataSource = null;
            dgvKetQua.DataSource = danhSachSV;

            txtTong.Text = danhSachSV.Count.ToString();
        }

        // Lấy giới tính
        private string LayGioiTinh()
        {
            if (rdoNam.Checked)
                return "Nam";
            else if (rdoNu.Checked)
                return "Nữ";

            return "";
        }

        // Xóa nội dung nhập
        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiem.Clear();

            rdoNam.Checked = false;
            rdoNu.Checked = false;

            txtMaSV.Focus();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void btnThem_Click(object sender, EventArgs e)
        {

        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {

        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {

        }
    }
}
