using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    public class LopHoc
    {
        private string malop;
        private string tenlop;
        private DateTime ngaykhaigiang;

        private int siso;
        // FK
        private string makh;
        private string magv;
        private string maphong;

        private KhoaHoc khoahoc;
        private GiaoVien giaovien;
        private PhongHoc phonghoc;
        private List<DangKy> dsdangky;      // Sẽ tạo ra 1 List danh sách đơn đăng kí ở đây
        public LopHoc()
        {
            dsdangky = new List<DangKy>();
        }

        public LopHoc(string malop, string tenlop, DateTime ngaykhaigiang, int siso,
            string makh, string magv, string maphong)
        {
            this.malop = malop;
            this.tenlop = tenlop;
            this.ngaykhaigiang = ngaykhaigiang;
            this.siso = siso;
            this.makh = makh;
            this.magv = magv;
            this.maphong = maphong;
            this.dsdangky = new List<DangKy>();
        }
        // Tao { get; set; }
        //Thuoc tinh cua thuc the ngay
        public string getMalop()            { return malop;}
        public void setMalop()              { this.malop = malop;}
        public string getTenlop()           { return tenlop;}
        public void setTenlop()             { this.tenlop = tenlop;}
        public DateTime getNgaykhaigiang()  { return ngaykhaigiang;}
        public void setNgaykhaigiang()      { this.ngaykhaigiang = ngaykhaigiang;}
        public int getSiso()                { return siso;}
        public void setSiso()               { this.siso = siso;}
        // Cac FK: foreign key
        public string getMakh()             { return makh;}
        public void setMakh()               { this.makh = makh;}
        public string getMagv()             { return magv;}
        public void setMagv()               { this.magv = magv;}
        public string getMaphong()          { return maphong;}
        public void setMaphong()            { this.maphong = maphong;}
        //
        public KhoaHoc getKhoahoc()         { return khoahoc; }
        public void setKhoahoc(KhoaHoc khoahoc){this.khoahoc = khoahoc;}
        public GiaoVien getGiaovien()       { return giaovien;}
        public void setGiaovien(GiaoVien giaovien)  { this.giaovien = giaovien; }
        public PhongHoc getPhonghoc()       { return phonghoc;}
        public void setPhonghoc(PhongHoc phonghoc)  { this.phonghoc = phonghoc;}
    }   
}
