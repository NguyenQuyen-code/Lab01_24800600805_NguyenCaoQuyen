using Lab01_02_DSSinhVien;
using System.Linq;
using System.Collections.Generic;
Console.OutputEncoding = System.Text.Encoding.UTF8;
List<Student> danhsach = new List<Student>();
bool tieptuc = true;
while (tieptuc)
{
    Console.WriteLine("=== QUẢN LÝ SINH VIÊN ===");
    Console.WriteLine("1. Thêm sinh viên");
    Console.WriteLine("2. Xuất danh sách sinh viên");
    Console.WriteLine("3. Tìm kiếm theo họ tên");
    Console.WriteLine("4. Lọc theo khoa");
    Console.WriteLine("5. Sắp xếp theo điểm trung bình (giảm dần)");
    Console.WriteLine("6. Thống kê theo khoa");
    Console.WriteLine("0. Thoát chương trình");
    Console.WriteLine("Chọn chức năng: ");
    string? luachon = Console.ReadLine();
    switch (luachon)
    {
        case "1": ThemSinhVien();break;
        case "2": XuatDanhSach(danhsach);break;
        case "3": TimKiemTheoHoTen();break;
        case "4": LocTheoKhoa();break;
        case "5": SapXepTheoDiemTB();break;
        case "6": ThongKeTheoKhoa();break;
        case "0": tieptuc=false;break;
        default: Console.WriteLine("Lua chon không hợp lệ"); break;
        
    }
    if (tieptuc)
    {
        Console.WriteLine("\nNhan phím bất kì để tiếp tục");
        Console.ReadLine();
    }
}

void ThongKeTheoKhoa()
{
    Console.WriteLine("\n--- THONG KE THEO KHOA ---");

    if (!danhsach.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }

    var thongKe = danhsach
        .GroupBy(x => x.Khoa)
        .Select(g => new
        {
            Khoa = g.Key,
            SoLuong = g.Count(),
            DiemTrungBinh = g.Average(x => x.DiemTB)
        })
        .OrderByDescending(x => x.SoLuong);

    foreach (var nhom in thongKe)
    {
        Console.WriteLine("Khoa: {0,-15} | So luong: {1,3} | Diem TB: { 2:0.00}", 
            nhom.Khoa, nhom.SoLuong, nhom.DiemTrungBinh); 
    } 
}

void SapXepTheoDiemTB()
{
    var ketQua = danhsach.OrderByDescending(x => x.DiemTB).ToList();
    XuatDanhSach(ketQua);
}

void LocTheoKhoa()
{
    Console.Write("\nNhap khoa can loc: ");
    string khoa = Console.ReadLine();
    var ketQua = danhsach.Where(x =>
       x.Khoa.Equals(khoa, StringComparison.OrdinalIgnoreCase)).ToList();

    XuatDanhSach(ketQua);
}

void TimKiemTheoHoTen()
{
    Console.Write("\nNhap ten can tim: ");
    string tuKhoa = Console.ReadLine();

    var ketQua = danhsach.Where(x =>
        x.HoTen.Contains(tuKhoa, StringComparison.OrdinalIgnoreCase)).ToList();
  
 
 
    XuatDanhSach(ketQua); 
}

void XuatDanhSach(List<Student> ds)
{
    Console.WriteLine("\n--- DANH SACH SINH VIEN ---");
    if (!ds.Any())
    {
        Console.WriteLine("(Khong co du lieu)");
        return;
    }
    foreach (var sv in ds)
        Console.WriteLine(sv);
}

void ThemSinhVien()
{
    Console.WriteLine("\n--- THEM SINH VIEN ---");

    Console.Write("Ma so: ");
    string maSo = Console.ReadLine();

    Console.Write("Ho ten: ");
    string hoTen = Console.ReadLine();

    Console.Write("Khoa: ");
    string khoa = Console.ReadLine();

    double diemTB = NhapSoThuc("Diem trung binh (0-10): ", 0, 10);

    Console.Write("So dien thoai (co the bo trong): ");
    string sdtInput = Console.ReadLine();
    string? soDienThoai = string.IsNullOrWhiteSpace(sdtInput) ? null :
sdtInput;

    danhsach.Add(new Student(maSo, hoTen, khoa, diemTB, soDienThoai));
    Console.WriteLine("=> Them thanh cong!");
}

double NhapSoThuc(string thongBao, int min, int max)
{
    double gtri;
    while (true)
    {
        
 
        Console.Write(thongBao);
if (double.TryParse(Console.ReadLine(), out gtri) && gtri >= min &&gtri <= max)
    return gtri;
Console.WriteLine("=> Gia tri khong hop le, nhap lai (tu " + min + " den " + max + ")."); 
    }
}