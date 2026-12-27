using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    public class PhieuThu
    {
        private string mapt;  //PK
        private DateTime ngaythu;
        private double sotienthu;
        private string noidung;
        //FK

        private string madk;
        private string manv;

        private DangKy dangky;
        private NhanVien nhanvien;

        public PhieuThu(string mapt, DateTime ngaythu, double sotienthu, string noidung,
            string madk, string manv)
        {
            this.mapt = mapt;
            this.ngaythu = ngaythu;
            this.sotienthu = sotienthu;
            this.noidung = noidung;
            this.madk = madk;
            this.manv = manv;
        }

        // { get; set;}

        public string getMapt()     { return mapt;}
        public void setMapt()       { this.mapt = mapt;}
        public DateTime getNgaythu(){ return ngaythu;}
        public void setNgaythu()    { this.ngaythu = ngaythu;}
        public double getSotienthu(){ return sotienthu;}
        public void setSotienthu()  { this.sotienthu = sotienthu;}
        public string getNoidung()  { return noidung; }
        public void setNoidung()    { this.noidung = noidung; }
        public string getMadk()     { return madk; }
        public void setMadk()       { this.madk = madk; }
        public string getManv()     { return manv; }
        public void setManv()       { this.manv = manv; }
        public DangKy getDangky()   { return dangky; }
        public void setDangky (DangKy dangky) 
        { 
            this.dangky = dangky;
            if (dangky != null) this.madk = dangky.getMadk();   // Để dòng bộ dữ liệu với khoa ngoại 
        }
        public NhanVien getNhanvien() { return nhanvien; }
        public void setNhanvien(NhanVien nhanvien) 
        { 
            this.nhanvien = nhanvien;
            if (nhanvien != null) this.manv = nhanvien.getManv();
        }

    }
}
