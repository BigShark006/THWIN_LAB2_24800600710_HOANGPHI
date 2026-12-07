using System.Globalization;
using System.Text.RegularExpressions;

namespace Bai03
{
    public partial class Form1 : Form
    {
        private const int GiaVe = 80_000;
        private const int GioiHanGhe = 8;
        private readonly List<string> gheDangChon = new();
        private readonly HashSet<string> gheDaBan = new(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Button> nutGhe = new(StringComparer.OrdinalIgnoreCase);

        public Form1()
        {
            InitializeComponent();
            NapDanhSachGhe();
            GanSuKien();
            gheDaBan.UnionWith(new[] { "A1", "B2" });
            if (cboPhim.Items.Count > 0 && cboPhim.SelectedIndex < 0)
                cboPhim.SelectedIndex = 0;
            CapNhatTrangThai();
        }

        private void NapDanhSachGhe()
        {
            var danhSachNut = Controls.OfType<Button>()
                .Where(n => n != btnXacNhan && n != btnHuyChon)
                .Where(n => Regex.IsMatch(n.Text, "^[A-E][1-8]$"))
                .ToList();

            foreach (Button nut in danhSachNut)
            {
                string maGhe = nut.Text.Trim().ToUpperInvariant();
                nut.Tag = maGhe;
                if (!nutGhe.TryAdd(maGhe, nut))
                    throw new InvalidOperationException($"Mã ghế {maGhe} đang bị trùng trên form.");
            }

            if (nutGhe.Count != 40)
                throw new InvalidOperationException($"Form cần có đủ 40 nút ghế A1-E8. Hiện tìm thấy {nutGhe.Count} nút có nhãn ghế hợp lệ.");
        }

        private void GanSuKien()
        {
            foreach (Button nut in nutGhe.Values)
                nut.Click += btnGhe_Click;
            cboPhim.SelectedIndexChanged += cboPhim_SelectedIndexChanged;
        }

        private void btnGhe_Click(object? sender, EventArgs e)
        {
            if (sender is not Button nut || nut.Tag is not string maGhe) return;
            if (gheDaBan.Contains(maGhe))
            {
                MessageBox.Show("Ghế đã được đặt.", "Ghế đã bán", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (gheDangChon.Contains(maGhe))
                gheDangChon.Remove(maGhe);
            else
            {
                if (gheDangChon.Count >= GioiHanGhe)
                {
                    MessageBox.Show("Mỗi lượt đặt tối đa 8 ghế!", "Vượt giới hạn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                gheDangChon.Add(maGhe);
            }
            CapNhatTrangThai();
        }

        private void btnXacNhan_Click(object? sender, EventArgs e)
        {
            if (gheDangChon.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 ghế!", "Chưa chọn ghế", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string danhSach = string.Join(", ", gheDangChon.OrderBy(x => x));
            int tongTien = gheDangChon.Count * GiaVe;
            string tongTienText = tongTien.ToString("N0", CultureInfo.GetCultureInfo("vi-VN"));
            if (MessageBox.Show($"Xác nhận đặt {gheDangChon.Count} ghế: {danhSach}\nTổng tiền: {tongTienText}đ?",
                "Xác nhận đặt vé", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            gheDaBan.UnionWith(gheDangChon);
            gheDangChon.Clear();
            CapNhatTrangThai();
            MessageBox.Show("Đặt vé thành công! Chúc bạn xem phim vui vẻ.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnHuyChon_Click(object? sender, EventArgs e)
        {
            gheDangChon.Clear();
            CapNhatTrangThai();
        }

        private void cboPhim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            gheDangChon.Clear();
            gheDaBan.Clear();
            CapNhatTrangThai();
        }

        private void CapNhatTrangThai()
        {
            lblGheDaChon.Text = gheDangChon.Count == 0 ? "(chưa chọn ghế nào)" : string.Join(", ", gheDangChon);
            lblTongTien.Text = $"{(gheDangChon.Count * GiaVe).ToString("N0", CultureInfo.GetCultureInfo("vi-VN"))}đ";
            foreach (var (maGhe, nut) in nutGhe)
                nut.BackColor = gheDaBan.Contains(maGhe) ? Color.IndianRed :
                    gheDangChon.Contains(maGhe) ? Color.Gold : Color.White;
        }

        private void Form1_Load(object? sender, EventArgs e) { }
        private void label3_Click(object? sender, EventArgs e) { }
        private void panel1_Paint(object? sender, PaintEventArgs e) { }
    }
}
