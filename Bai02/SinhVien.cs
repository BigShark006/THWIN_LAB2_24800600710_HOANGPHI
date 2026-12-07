using System;
using System.Collections.Generic;
using System.Text;

namespace Bai02
{
    internal class SinhVien
    {
        public SinhVien(string maSV, string hoTen, DateTime ngaySinh, string gioiTinh, string nganh, double diem)
        {
            MaSV = maSV;
            HoTen = hoTen;
            NgaySinh = ngaySinh;
            GioiTinh = gioiTinh;
            Nganh = nganh;
            Diem = diem;
        }

        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public DateTime NgaySinh { get; set; }
        public string GioiTinh { get; set; }
        public string Nganh { get; set; }
        public double Diem { get; set; }
    }
}
