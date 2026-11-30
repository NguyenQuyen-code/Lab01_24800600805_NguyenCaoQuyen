using System;
using System.Collections.Generic;
using System.Text;

namespace Lab01_02_DSSinhVien
{
    public class Student
    {
        public Student(string maSo, string hoTen, string khoa, double diemTB, string? soDienThoai)
        {
            MaSo = maSo;
            HoTen = hoTen;
            Khoa = khoa;
            DiemTB = diemTB;
            SoDienThoai = soDienThoai;
        }

        public string MaSo { get; set; }
        public string HoTen { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        public string? SoDienThoai { get; set; }

        public override string ToString()
        {
            return $"Mã số:{MaSo}- Họ Tên:{HoTen}- Khoa: {Khoa}- DiemTB: {DiemTB: 0.0}- SĐT:{SoDienThoai}";
        }
    }
}
