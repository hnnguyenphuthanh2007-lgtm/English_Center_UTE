using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    class MainApp
    {
        //chuan bi du lieu
        public static List<NhanVien> dsnhanvien;
        public static List<HocVien> dshocvien;
        public static List<GiaoVien> dsgiaovien;
        public static List<ChuongTrinh> dschuongtrinh;
        public static List<PhongHoc> dsphonghoc;
        public static List<KhoaHoc> dskhoahoc;
        public static List<LopHoc> dslophoc;
        public static List<DangKy> dsdangky;
        public static List<PhieuThu> dsphieuthu;


        // HAM MAAIN CHINH@@@@@
        static void Main(string[] args)
        {
            // todo auto-generated method stub

            // tao danh sach chuong trinh
            // 1. Tao danh sach chuongtrinh
            dschuongtrinh = new List<ChuongTrinh>();
            Taodschuongtrinh();

            // 2. Tao danh sach khochoc
            dskhoahoc = new List<KhoaHoc>();
            Taodskhoahoc();

            // 3. Tao danh sach giaovien
            dsgiaovien = new List<GiaoVien>();
            Taodsgiaovien();

            // 4. Tao ds phonghoc
            dsphonghoc = new List<PhongHoc>();
            Taodsphonghoc();

            // 5. Tao ds lophoc
            dslophoc = new List<LopHoc>();
            Taodslophoc();

            // 6. Tao ds hocvien
            dshocvien = new List<HocVien>();
            Taodshocvien();

            // 7. Tao ds nhanvien
            dsnhanvien = new List<NhanVien>();
            Taodsnhanvien();

            // 8. Tao danh sach dangky
            dsdangky = new List<DangKy>();
            Taodsdangky();

            //9. Tao ds phieu thu
            dsphieuthu = new List<PhieuThu>();
            Taodsphieuthu();

            // ------ Giới thiệu về trung tâm English_center_UTE -------

            //Console.WriteLine("Khoi tao du lieu he thong English_center_UTE thanh cong!!");
            //Console.WriteLine("Tong quan ve trung tam -.-");
            //Console.WriteLine($"Chuong trinh:  {dschuongtrinh.Count} | Khoa hoc: {dskhoahoc.Count} | Lop hoc: {dslophoc.Count}");
            //Console.WriteLine($"Giao vien:  {dsgiaovien.Count} | Phong hoc: {dsphonghoc.Count} | Hoc vien: {dshocvien.Count}");
            //Console.WriteLine($"Nhan vien:  {dsnhanvien.Count} | Dang ky: {dsdangky.Count} | Phieu thu: {dsphieuthu.Count}");


            //----------------- Thực hiện các câu hỏi trong bài thầy giao ---------------------
            Cau_1();
            Console.WriteLine();

            Cau_2();
            Console.WriteLine();

            Cau_3();
            Console.WriteLine();

            Cau_4();
            Console.WriteLine();

            Cau_5();
            Console.WriteLine();

            Cau_6();
            Console.WriteLine();

            Cau_7();
            Console.WriteLine();

            Cau_8();
            Console.WriteLine();

            Cau_9();
            Console.WriteLine();

            Cau_10();
            Console.WriteLine();

            Cau_11();
            Console.WriteLine();

            Cau_12();
            Console.WriteLine();

            Cau_13();
            Console.WriteLine();

            Cau_14();
            Console.WriteLine();

            Cau_15();
            Console.WriteLine();

        }
        // Tao danh sach du lieu mau 
        public static void Taodschuongtrinh()
        {
            dschuongtrinh.Add(new ChuongTrinh("CT01", "Tieng Anh Giao Tiep", "Luyen nghe noi phan xa"));
            dschuongtrinh.Add(new ChuongTrinh("CT02", "Luyen Thi TOEIC", "Chuan dau ra TOEIC cho sinh vien UTE"));
            dschuongtrinh.Add(new ChuongTrinh("CT03", "Luyen Thi IELTS", "Chuong trinh hoc thuat 6.5+"));
        }

        public static void Taodskhoahoc()
        {
            dskhoahoc.Add(new KhoaHoc("KH01", "Giao Tiep Co Ban", 2500000, "10 tuan", "CT01"));
            dskhoahoc.Add(new KhoaHoc("KH02", "Giao Tiep Nang Cao", 3200000, "12 tuan", "CT01"));
            dskhoahoc.Add(new KhoaHoc("KH03", "TOEIC 550+", 3500000, "12 tuan", "CT02"));
            dskhoahoc.Add(new KhoaHoc("KH04", "TOEIC 750+", 4200000, "14 tuan", "CT02")); // Cau 05: chua mo lop
            dskhoahoc.Add(new KhoaHoc("KH05", "IELTS Foundation", 5000000, "16 tuan", "CT03"));
        }

        public static void Taodsgiaovien()
        {
            dsgiaovien.Add(new GiaoVien("GV01", "Nguyen Thi Minh Anh", "minhanh@ute.edu.vn", "Giao tiep")); // 2 lop, 2 khoa
            dsgiaovien.Add(new GiaoVien("GV02", "Tran Quoc Bao", "quocbao@ute.edu.vn", "TOEIC"));         // 2 lop, 1 khoa
            dsgiaovien.Add(new GiaoVien("GV03", "Le Hoang Nam", "hoangnam@ute.edu.vn", "IELTS"));          // 1 lop, 1 khoa
            dsgiaovien.Add(new GiaoVien("GV04", "Pham Thu Ha", "thuha@ute.edu.vn", "TOEIC"));              // Cau 08: chua co lop
        }

        public static void Taodsphonghoc()
        {
            dsphonghoc.Add(new PhongHoc("P101", "Phong A1-101", 2, "Tang 1 - Khu A"));  // Suc chua nho de test Cau 07 (day)
            dsphonghoc.Add(new PhongHoc("P102", "Phong A1-102", 3, "Tang 1 - Khu A"));  // Suc chua nho de test Cau 07 (day)
            dsphonghoc.Add(new PhongHoc("P201", "Phong B2-201", 20, "Tang 2 - Khu B"));
        }

        public static void Taodslophoc()
        {
            // Cau 01: thang 10/2026 (LH01, LH02, LH03) | Cau 02: CT02 (LH03, LH04) | Cau 06: LH05 si so 0
            dslophoc.Add(new LopHoc("LH01", "GT-CB-Sang246", new DateTime(2026, 10, 5), 2, "KH01", "GV01", "P101"));
            dslophoc.Add(new LopHoc("LH02", "GT-NC-Toi246", new DateTime(2026, 10, 15), 20, "KH02", "GV01", "P201"));
            dslophoc.Add(new LopHoc("LH03", "TOEIC550-Sang357", new DateTime(2026, 10, 5), 3, "KH03", "GV02", "P102"));
            dslophoc.Add(new LopHoc("LH04", "TOEIC550-Toi357", new DateTime(2026, 9, 10), 20, "KH03", "GV02", "P201"));
            dslophoc.Add(new LopHoc("LH05", "IELTS-Toi246", new DateTime(2026, 11, 2), 20, "KH05", "GV03", "P201"));
        }

        public static void Taodshocvien()
        {
            dshocvien.Add(new HocVien("HV01", "Nguyen Van An", "15/03/2005", "an.nv@gmail.com"));
            dshocvien.Add(new HocVien("HV02", "Tran Thi Binh", "22/07/2005", "binh.tt@gmail.com"));
            dshocvien.Add(new HocVien("HV03", "Le Minh Cuong", "09/11/2004", "cuong.lm@gmail.com"));
            dshocvien.Add(new HocVien("HV04", "Pham Ngoc Diep", "01/05/2006", "diep.pn@gmail.com"));
            dshocvien.Add(new HocVien("HV05", "Doan Minh Duc", "10/08/2005", "duc.dm@gmail.com"));
            dshocvien.Add(new HocVien("HV06", "Hoang Gia Huy", "18/12/2005", "huy.hg@gmail.com")); // Cau 10: chua ghi danh
        }

        public static void Taodsnhanvien()
        {
            dsnhanvien.Add(new NhanVien("NV01", "Vo Thi Kim Loan", "Ke toan", "loan.vtk@ute.edu.vn"));
            dsnhanvien.Add(new NhanVien("NV02", "Doan Van Khanh", "Thu ngan", "khanh.dv@ute.edu.vn"));
            dsnhanvien.Add(new NhanVien("NV03", "Nguyen Ngoc Tram", "Giao vu", "tram.nn@ute.edu.vn"));
        }

        public static void Taodsdangky()
        {
            // HV01 hoc 3 lop (Cau 03, Cau 09)
            dsdangky.Add(new DangKy("DK01", new DateTime(2026, 9, 20), 2500000, "HV01", "LH01", 9.0));
            dsdangky.Add(new DangKy("DK02", new DateTime(2026, 9, 25), 3500000, "HV01", "LH03"));
            dsdangky.Add(new DangKy("DK03", new DateTime(2026, 9, 15), 3200000, "HV01", "LH02"));

            // HV02 hoc 2 lop (Cau 09) -> LH01 du 2/2 cho (Cau 07)
            dsdangky.Add(new DangKy("DK04", new DateTime(2026, 9, 21), 2500000, "HV02", "LH01", 9.0));
            dsdangky.Add(new DangKy("DK05", new DateTime(2026, 9, 26), 3500000, "HV02", "LH03"));

            // HV03 hoc 2 lop (Cau 09) -> LH03 du 3/3 cho (Cau 07)
            dsdangky.Add(new DangKy("DK06", new DateTime(2026, 9, 27), 3500000, "HV03", "LH03"));
            dsdangky.Add(new DangKy("DK07", new DateTime(2026, 8, 25), 3500000, "HV03", "LH04", 8.5));

            // HV04 hoc 2 lop (Cau 09)
            dsdangky.Add(new DangKy("DK08", new DateTime(2026, 9, 28), 3200000, "HV04", "LH02"));
            dsdangky.Add(new DangKy("DK10", new DateTime(2026, 8, 30), 3500000, "HV04", "LH04", 7.5)); // Cau 04, Cau 12

            // HV05 hoc 1 lop (chua dong tien - Cau 11)
            dsdangky.Add(new DangKy("DK09", new DateTime(2026, 8, 28), 3500000, "HV05", "LH04"));
        }

        public static void Taodsphieuthu()
        {
            // DK01 dong du qua 2 lan (Cau 12)
            dsphieuthu.Add(new PhieuThu("PT01", new DateTime(2026, 9, 20), 1500000, "Dong dot 1 - DK01", "DK01", "NV01"));
            dsphieuthu.Add(new PhieuThu("PT02", new DateTime(2026, 10, 2), 1000000, "Dong dot 2 - DK01", "DK01", "NV02"));

            // DK02 dong du 1 lan
            dsphieuthu.Add(new PhieuThu("PT03", new DateTime(2026, 9, 25), 3500000, "Dong du - DK02", "DK02", "NV01"));

            // DK03, DK04, DK08 dong 1 phan -> con no (Cau 11)
            dsphieuthu.Add(new PhieuThu("PT04", new DateTime(2026, 9, 15), 1500000, "Dong coc - DK03", "DK03", "NV02"));
            dsphieuthu.Add(new PhieuThu("PT05", new DateTime(2026, 9, 21), 1000000, "Dong coc - DK04", "DK04", "NV01"));
            dsphieuthu.Add(new PhieuThu("PT07", new DateTime(2026, 10, 5), 2000000, "Dong dot 1 - DK08", "DK08", "NV02"));

            // DK07 dong du trong thang 8/2026 (Cau 13)
            dsphieuthu.Add(new PhieuThu("PT06", new DateTime(2026, 8, 25), 3500000, "Dong du - DK07", "DK07", "NV01"));

            // DK10 dong du qua 3 lan (Cau 04, Cau 12)
            dsphieuthu.Add(new PhieuThu("PT08", new DateTime(2026, 9, 1), 1500000, "Dong dot 1 - DK10", "DK10", "NV01"));
            dsphieuthu.Add(new PhieuThu("PT09", new DateTime(2026, 9, 15), 1000000, "Dong dot 2 - DK10", "DK10", "NV02"));
            dsphieuthu.Add(new PhieuThu("PT10", new DateTime(2026, 10, 1), 1000000, "Dong dot 3 - DK10", "DK10", "NV01"));

        }
        // -------------------------------------------------------------------------------------------------
        // CÁC CÂU TRUY VẤN TRONG BỘ CÂU HỎI:

        // CÂU 1: Lọc các lớp có ngày khai giảng từ 01/10/2026 đến hết 31/10/2026. In mã lớp, tên lớp và ngày
        // khai giảng, sắp ngày tăng dần rồi theo mã lớp.
        public static void Cau_1()
        {
            var tungay = new DateTime(2026, 10, 1);
            var denngay = new DateTime(2026, 10, 31);
            var kq = dslophoc
                .Where(lop => lop.getNgaykhaigiang() >= tungay && lop.getNgaykhaigiang() <= denngay)   // Dùng để lọc theo điều kiện
                .OrderBy(lop => lop.getNgaykhaigiang())       // Sắp xếp tăng dần theo khóa chính là ngaykhaigiang
                .ThenBy(lop => lop.getMalop());               // Sắp xếp phụ nếu các lớp có cùng ngày khai giảng thì xếp theo mã lớp
            foreach (var lop in kq)          // vòng lặp duyệt từng phần tử bên trong danh sách kq
            {
                Console.WriteLine($"Ma lop: {lop.getMalop()} | Ten lop: {lop.getTenlop()} | Ngay khai giang: {lop.getNgaykhaigiang():dd/MM/yy}");
            }
        }

        // CÂU 2: Với chương trình CT02, lần theo lớp -> khóa -> chương trình. In mã lớp, tên khóa, tên chương
        // trình và tên giảng viên.Sắp theo mã lớp.
        public static void Cau_2(string mact = "CT02")
        {
            var kq = dslophoc
                .Join(dskhoahoc, lop => lop.getMakh(), kh => kh.getMakh(), (lop, kh) => new { lop, kh })                // Ở lệnh Join tức là nó sẽ kết nối 2 cặp khóa phù hợp với nhau sao cho trùng khớp 
                .Join(dschuongtrinh, x => x.kh.getMact(), ct => ct.getMact(), (x, ct) => new { x.lop, x.kh, ct })
                .Join(dsgiaovien, x => x.lop.getMagv(), gv => gv.getMagv(), (x, gv) => new { x.lop, x.kh, x.ct, gv })
                .Where(x => x.ct.getMact() == mact)         // Lọc nếu biến nào là CT02 mới đc vào 
                .OrderBy(x => x.lop.getMalop());            // Sắp xếp tăng dần theo mã lớp học 
            foreach (var item in kq)
            {
                Console.WriteLine($"Ma lop: {item.lop.getMalop()} | Ten khoa hoc: {item.kh.getTenkh()}" +
                    $" | Ten chuong trinh: {item.ct.getTenct()} | Ten giao vien: {item.gv.getHoten()}");       // In ra như thường 
            }

        }

        // CÂU 3: Tra học viên HV01. Với mỗi lần đăng ký, in mã lớp, tên lớp, ngày đăng ký và học phí đã chốt.
        // Sắp ngày đăng ký tăng dần.
        public static void Cau_3(string mahv = "HV01")
        {
            var kq = dsdangky
                .Where(dk => dk.getMahv() == mahv)
                .Join(dslophoc, dk => dk.getMalop(), lop => lop.getMalop(), (dk, lop) => new { dk, lop })
                .OrderBy(x => x.dk.getNgaydk());
            foreach (var item in kq)
            {
                Console.WriteLine($"Ma lop: {item.lop.getMalop()} | Ten lep: {item.lop.getTenlop()}" +
                    $"| Ngay đang ky: {item.dk.getNgaydk():dd/MM/yy} | Tong hoc phi: {item.dk.getHocphichot():N0}");
            }
        }

        // CÂU 4: Với DK10, liệt kê từng số phiếu, ngày thu, số tiền, họ tên người thu. Sắp theo ngày rồi theo số
        // phiếu.
        public static void Cau_4(string madk = "DK10")
        {
            var kq = dsphieuthu
                .Where(dk => dk.getMadk() == madk)
                .Join(dsnhanvien, pt => pt.getManv(), nv => nv.getManv(), (pt, nv) => new { pt, nv })
                .OrderBy(x => x.pt.getNgaythu())
                .ThenBy(x => x.pt.getMapt());
            foreach (var item in kq)
            {
                Console.WriteLine($"Ma phieu: {item.pt.getMapt()} | Ngay thu: {item.pt.getNgaythu():dd/MM/yy} " +
                    $"| So tien thu: {item.pt.getSotienthu():N0} | Ten nhan vien: {item.nv.getHoten()}");
            }
        }

        // CÂU 5: Từ danh mục khoa học, tìm các khóa học chưa có lớp nào. In mã khóa, tên khoa và tên chương trình.

        public static void Cau_5()
        {
            var kq = dskhoahoc
                .Where(kh => !dslophoc.Any(lop => lop.getMakh() == kh.getMakh()))
                .Join(dschuongtrinh, kh => kh.getMact(), ct => ct.getMact(), (kh, ct) => new { kh, ct });
            foreach (var item in kq)
            {
                Console.WriteLine($"Ma khoa hoc: {item.kh.getMakh()} | Ten khoa hoc: {item.kh.getTenkh()} " +
                    $"| Ten chương trinh: {item.ct.getTenct()}");
            }
        }

        // CÂU 6: Với tất cả lớp, in mã lớp, sức chứa phòng, số học viên đăng ký và số chỗ còn lại. Lớp chưa có
        // đăng ký có sĩ số bằng 0.Sắp theo mã lớp.
        public static void Cau_6()
        {
            var kq = dslophoc
                .Join(dsphonghoc, lop => lop.getMaphong(), ph => ph.getMaphong(),
                (lop, ph) => new
                {
                    malop = lop.getMalop(),                                         // Ở đây thì mình gán luôn giá trị cho biến 
                    succhua = ph.getSucchua(),                                      // nên không cần phải truy xuất như cũ nữa (vd: x.)
                    siso = dsdangky.Count(dk => dk.getMalop() == lop.getMalop())

                })
                .Select(x => new
                {
                    x.malop,
                    x.succhua,
                    x.siso,
                    conlai = x.succhua - x.siso
                })
                .OrderBy(x => x.malop);
            foreach (var item in kq)
            {
                Console.WriteLine($"Ma lop: {item.malop} | Suc chua: {item.succhua} | Si so: {item.siso} | Con lai: {item.conlai}");
            }
        }

        // CÂU 7: Gửi giáo vụ danh sách lớp có sĩ số bằng hoặc vượt sức chứa phòng. In mã lớp, tên phòng, sĩ số
        // và sức chứa.
        public static void Cau_7()
        {
            var kq = dslophoc
                .Join(dsphonghoc, lop => lop.getMaphong(), ph => ph.getMaphong(),
                (lop, ph) => new
                {
                    malop = lop.getMalop(),
                    tenphong = ph.getTenphong(),
                    succhua = ph.getSucchua(),
                    siso = dsdangky.Count(dk => dk.getMalop() == lop.getMalop())
                })
                .Where(x => x.siso >= x.succhua);
            foreach(var item in kq)
            {
                Console.WriteLine($"Ma lop: {item.malop} | Ten phong: {item.tenphong} " +
                    $"| Si so: {item.siso} | Suc chua: {item.succhua}");
            }
        }

        // CAU 8: Theo từng giảng viên, đếm số lớp phụ trách và số khóa học khác nhau đã dạy. Giữ cả giảng viên
        // chưa có lớp. In mã giảng viên, họ tên và hai số đếm.
        public static void Cau_8()
        {
            var kq = dsgiaovien
                .Select(gv =>          // Select giúp đi qua từng giáo viên trong dsgiaovien đến hết 
                {                      // Đối với từng giảng viên thì mình sẽ tự tính toán các con số bên trong. 
                    var dslopcuagv = dslophoc               // Tạo 1 danh sách chưa các lớp mà giáo viên đó phụ trách
                    .Where(lop => lop.getMagv() == gv.getMagv())        // Điều kiện lọc là magv phải trùng với magv của lớp học đó          
                    .ToList();                                          // ToList() để lọc 1 lần duy nhất rồi chuyền thành list đó sau này không cần phải lọc lại nữa 
                    return new                                          // dùng để gom các thông tin thành 1 đối tượng tạm để lưu vào kq
                    {           
                        magv = gv.getMagv(),                            
                        hotengv = gv.getHoten(),
                        solopphutrach = dslopcuagv.Count(),             // Đếm sô lớp phụ trách 
                        sokhoahoc = dslopcuagv.Select(lop => lop.getMakh()).Distinct().Count()      // lấy ra mã khóa học sau đó lọc trùng lặp (vì lớp học đó có thể trùng khóa học) và cuối cùng đếm lại số khóa học
                    };
                });
            foreach (var item in kq)
            {
                Console.WriteLine($"Ma gv: {item.magv} | Ten: {item.hotengv} " +
                    $"| so lop phu trach: {item.solopphutrach} | So khoa hoc: {item.sokhoahoc}");
            }
                
        }

        // CAU 9: Tìm các học viên đăng ký ít nhất hai lớp. In mã học viên, họ tên và số lớp khác nhau. Sắp số lớp
        // giảm đần, sau đó theo mã học viên.
        public static void Cau_9()
        {
            var kq = dshocvien
                .Select(hv =>
                {
                    var dsdkcuahv = dsdangky
                    .Where(dk => dk.getMahv() == hv.getMahv())
                    .ToList();
                    return new
                    {
                        mahv = hv.getMahv(),
                        hotenhv = hv.getHoten(),
                        solopdk = dsdkcuahv.Select(dk => dk.getMalop()).Distinct().Count()
                    };
                })
                .Where(x => x.solopdk >= 2)
                .OrderByDescending(x => x.solopdk)
                .ThenBy(x => x.mahv);
            foreach(var item in kq)
            {
                Console.WriteLine($"Ma hv: {item.mahv} | Ten: {item.hotenhv} " +
                    $"| So lop: {item.solopdk}");
            }
        }

        // CAU 10: Tìm các học viên đã có trong hồ sơ nhưng chưa đăng ký lớp nào. In mã học viên và họ tên.
        public static void Cau_10()
        {
            var kq = dshocvien
                .Where(hv => !dsdangky.Any(dk => dk.getMahv() == hv.getMahv()));
            foreach(var item in kq)
            {
                Console.WriteLine($"Ma hv: {item.getMahv()} | Ten: {item.getHoten()}");
            }
        }

        // CAU 11: Tính cho từng mã đăng ký các cột học phí, đã thu, còn phải thu.
        // Đã thu bằng tổng các phiếu của đúng đăng ký đó.
        // Nếu chưa có phiếu, dùng 0. Chỉ xuất đăng ký còn nợ và sắp số nợ giảm dần.

        public static void Cau_11()
        {
            var kq = dsdangky
                .Select(dk =>
                {
                    double daThu = dsphieuthu
                    .Where(pt => pt.getMadk() == dk.getMadk())
                    .Sum(pt => pt.getSotienthu());
                    double hocPhi = dk.getHocphichot();
                    return new
                    {
                        madk = dk.getMadk(),
                        hocphi = hocPhi,
                        dathu = daThu,
                        conno = hocPhi - daThu
                    };
                })
                .Where(x => x.conno >= 0)
                .OrderByDescending(x => x.conno);
            foreach(var item in kq)
            {
                Console.WriteLine($"Ma dk: {item.madk} | Hoc phi: {item.hocphi} | Da thu: {item.dathu} " +
                    $"| Con no: {item.conno}");
            }
        }

        // CAU 12: Tìm đăng ký có ít nhất hai phiếu và tổng thực thu bằng học phí đã chốt.
        // In mã đăng ký, tên học viên, số phiếu, tổng thực thu.

        public static void Cau_12()
        {
            var kq = dsdangky
                .Join(dshocvien, dk => dk.getMahv(), hv => hv.getMahv(),
                (dk, hv) =>
                {
                    var dsPhieu = dsphieuthu
                    .Where(pt => pt.getMadk() == dk.getMadk())
                    .ToList();
                    return new
                    {
                        madk = dk.getMadk(),
                        tenhv = hv.getHoten(),
                        soPhieu = dsPhieu.Count(),
                        tongthu = dsPhieu.Sum(pt => pt.getSotienthu()),
                        hocphi = dk.getHocphichot()
                    };
                })
                .Where(x => x.soPhieu >= 2 && x.tongthu == x.hocphi);
            foreach(var item in kq)
            {
                Console.WriteLine($"Ma dk: {item.madk} | Ten: {item.tenhv} " +
                    $"| So phieu: {item.soPhieu} | Tong thuc thu: {item.tongthu}");
            }
                
        }

        // CAU 13: Nhóm phiếu theo cả năm và tháng của ngày thu. In năm, tháng, số phiếu, tổng thực thu.
        // Sắp theo thời gian và chỉ hiển thị tháng có phát sinh.
        public static void Cau_13()
        {
            var kq = dsphieuthu
                .GroupBy(pt => new
                {
                    Nam = pt.getNgaythu().Year,
                    Thang = pt.getNgaythu().Month,
                })
                .Select(group => new
                {
                    Nam = group.Key.Nam,
                    Thang = group.Key.Thang,
                    sophieu = group.Count(),
                    tongthu = group.Sum(pt => pt.getSotienthu())
                })
                .OrderBy(x => x.Nam)
                .ThenBy(x => x.Thang);
            foreach(var item in kq)
            {
                Console.WriteLine($"Nam: {item.Nam} | Thang: {item.Thang} " +
                    $"| So phieu: {item.sophieu} | Tong thu: {item.tongthu:N0}");
            }
        }

        // CAU 14: Với mỗi lớp, in mã lớp, số học viên đã có điểm và điểm trung bình của những người này.
        // Lớp chưa có điểm vẫn xuất hiện, với số lượng 0 và điểm trung bình NULL.
        public static void Cau_14()
        {
            var kq = dslophoc
                .Select(lop =>
                {
                    var dscodiem = dsdangky
                    .Where(dk => dk.getMalop() == lop.getMalop() && dk.getDiem().HasValue).ToList();
                    return new
                    {
                        malop = lop.getMalop(),
                        soluong = dscodiem.Count(),
                        diemTB = dscodiem.Count() > 0
                            ? dscodiem.Average(dk => dk.getDiem().Value)
                             : (double?)null
                    };
                });
            foreach(var item in kq)
            {
                string tb = item.diemTB.HasValue ? item.diemTB.Value.ToString("0.00") : "NULL";
                Console.WriteLine($"Ma lop: {item.malop} | So hv co diem: {item.soluong} " +
                    $"| Diem TB: {item.diemTB}");
            }
        }

        // CAU 15: Với mỗi lớp đã có điểm, tìm tất cả học viên đạt điểm cao nhất ngay trong lớp đó.
        // In mã lớp, mã học viên, họ tên và điểm. Giữ mọi người đồng hạng và bỏ qua lớp chưa có điểm.
        public static void Cau_15()
        {
            var kq = dsdangky
                .Where(dk => dk.getDiem().HasValue)             // chỉ lấy học viên đã có diểm bỏ qua các lớp chưa có điểm
                .Join(dshocvien, dk => dk.getMahv(), hv => hv.getMahv(),
                (dk, hv) => new
                {
                    malop = dk.getMalop(),
                    mahv = hv.getMahv(),
                    hoten = hv.getHoten(),
                    diem = dk.getDiem().Value
                })
                .GroupBy(x => x.malop)
                .SelectMany(group =>
                {
                    double maxdiem = group.Max(x => x.diem);
                    return group.Where(x => x.diem == maxdiem);
                })
                .OrderBy(x => x.malop)
                .ThenBy(x => x.mahv);
            foreach(var item in kq)
            {
                Console.WriteLine($"Ma lop: {item.malop} | Ma hv: {item.mahv} " +
                    $"| Ten: {item.hoten} | Diem: {item.diem}");
            }
        }
    }
}