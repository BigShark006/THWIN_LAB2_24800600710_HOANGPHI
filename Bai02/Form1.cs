using System.Globalization;

namespace Bai02
{
    public partial class Form1 : Form
    {
        private readonly List<SinhVien> danhSachSV = new();
        private BindingSource bindingSource = new();

        public Form1()
        {
            InitializeComponent();
            CauHinhBang();
            GanSuKien();
            lbNganh.SelectedIndex = 0;
            HienThi();
        }

        private void CauHinhBang()
        {
            dgvKetQua.AutoGenerateColumns = false;
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AllowUserToDeleteRows = false;
            dgvKetQua.ReadOnly = true;
            dgvKetQua.MultiSelect = false;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            colMSSV.DataPropertyName = nameof(SinhVien.MaSV);
            colHoTen.DataPropertyName = nameof(SinhVien.HoTen);
            colNgaySinh.DataPropertyName = nameof(SinhVien.NgaySinh);
            colNgaySinh.DefaultCellStyle.Format = "dd/MM/yyyy";
            colGioiTinh.DataPropertyName = nameof(SinhVien.GioiTinh);
            colNganh.DataPropertyName = nameof(SinhVien.Nganh);
            colDiem.DataPropertyName = nameof(SinhVien.Diem);
            colDiem.DefaultCellStyle.Format = "0.##";
        }

        private void GanSuKien()
        {
            btnThem.Click += btnThem_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            txtTimKiem.TextChanged += textBox2_TextChanged;
            dgvKetQua.SelectionChanged += dgvKetQua_SelectionChanged;
        }

        private void HienThi(IEnumerable<SinhVien>? danhSach = null)
        {
            bindingSource.DataSource = danhSach?.ToList() ?? danhSachSV.ToList();
            dgvKetQua.DataSource = bindingSource;
            txtTong.Text = danhSachSV.Count.ToString();
        }

        private string LayGioiTinh() => rdoNam.Checked ? "Nam" : rdoNu.Checked ? "Nữ" : "";

        private bool DocThongTin(out SinhVien? sinhVien)
        {
            sinhVien = null;
            var ma = txtMaSV.Text.Trim();
            var hoTen = txtHoTen.Text.Trim();
            var gioiTinh = LayGioiTinh();
            if (string.IsNullOrWhiteSpace(ma) || string.IsNullOrWhiteSpace(hoTen))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên và họ tên.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrEmpty(gioiTinh))
            {
                MessageBox.Show("Vui lòng chọn giới tính.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (lbNganh.SelectedItem is null)
            {
                MessageBox.Show("Vui lòng chọn khoa.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            double diem = 0;
            if (!string.IsNullOrWhiteSpace(txtDiem.Text) &&
                (!double.TryParse(txtDiem.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out diem) &&
                 !double.TryParse(txtDiem.Text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out diem) || diem < 0 || diem > 10))
            {
                MessageBox.Show("Điểm phải là số từ 0 đến 10 (có thể để trống).", "Điểm không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDiem.Focus();
                return false;
            }

            sinhVien = new SinhVien(ma, hoTen, dtpNgaySinh.Value.Date, gioiTinh, lbNganh.SelectedItem.ToString()!, diem);
            return true;
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiem.Clear();
            rdoNam.Checked = false;
            rdoNu.Checked = false;
            if (lbNganh.Items.Count > 0) lbNganh.SelectedIndex = 0;
            dgvKetQua.ClearSelection();
            txtMaSV.Focus();
        }

        private void textBox2_TextChanged(object? sender, EventArgs e)
        {
            var tuKhoa = txtTimKiem.Text.Trim();
            var ketQua = danhSachSV.Where(sv => sv.MaSV.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase) ||
                                                    sv.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase));
            HienThi(ketQua);
        }

        private void dgvKetQua_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvKetQua.CurrentRow?.DataBoundItem is not SinhVien sv) return;
            txtMaSV.Text = sv.MaSV;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            rdoNam.Checked = sv.GioiTinh == "Nam";
            rdoNu.Checked = sv.GioiTinh == "Nữ";
            lbNganh.SelectedItem = sv.Nganh;
            txtDiem.Text = sv.Diem == 0 ? "" : sv.Diem.ToString(CultureInfo.CurrentCulture);
        }

        private void button4_Click(object sender, EventArgs e) { }

        private void btnThem_Click(object? sender, EventArgs e)
        {
            if (!DocThongTin(out var sv) || sv is null) return;
            if (danhSachSV.Any(x => x.MaSV.Equals(sv.MaSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return;
            }
            danhSachSV.Add(sv);
            HienThi();
            LamMoi();
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            if (dgvKetQua.CurrentRow?.DataBoundItem is not SinhVien selected)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần cập nhật.", "Chưa chọn sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!DocThongTin(out var updated) || updated is null) return;
            if (danhSachSV.Any(x => !ReferenceEquals(x, selected) && x.MaSV.Equals(updated.MaSV, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã sinh viên đã tồn tại.", "Trùng mã", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            selected.MaSV = updated.MaSV;
            selected.HoTen = updated.HoTen;
            selected.NgaySinh = updated.NgaySinh;
            selected.GioiTinh = updated.GioiTinh;
            selected.Nganh = updated.Nganh;
            selected.Diem = updated.Diem;
            var index = danhSachSV.IndexOf(selected);
            HienThi();
            if (index >= 0 && index < dgvKetQua.Rows.Count) dgvKetQua.CurrentCell = dgvKetQua.Rows[index].Cells[0];
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            if (dgvKetQua.CurrentRow?.DataBoundItem is not SinhVien selected)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa.", "Chưa chọn sinh viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {selected.HoTen}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            danhSachSV.Remove(selected);
            HienThi();
            LamMoi();
        }

        private void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoi();
            HienThi();
        }
    }
}
