using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    public class DangKy
    {
        private string madk; //PK
        private DateTime ngaydk;
        private double hocphichot;
        private double? diem;
        //FK
        private string mahv;
        private string malop;
        private HocVien hocvien;
        private LopHoc lophoc;
        private List<PhieuThu> dsphieuthu;      //Khai bao 1 list các lần đóng tiền của học viên đó nếu chia ra nhiều đợt đóng

        private DangKy() { dsphieuthu = new List<PhieuThu>(); }
        
        public DangKy(string madk, DateTime ngaydk, double hocphichot,
            string mahv, string malop, double? diem = null)
        {
            this.madk = madk;
            this.ngaydk = ngaydk;
            this.hocphichot = hocphichot;
            this.diem = diem;
            this.mahv = mahv;
            this.malop = malop;
            this.dsphieuthu = new List<PhieuThu>();
        }
        
        public string getMadk(){ return madk;}
        public void setMadk(){this.madk = madk;}
        public DateTime getNgaydk(){ return ngaydk;}
        public void setNgaydk() {this.ngaydk = ngaydk;}
        public double getHocphichot(){return hocphichot;}
        public void setHocphichot(){this.hocphichot = hocphichot; }
        public double? getDiem(){return diem;}
        public void setDiem(){ this.diem = diem;}
        public string getMahv(){ return mahv;}
        public void setMahv(){this.mahv = mahv;}
        public string getMalop(){return malop;}
        public void setMalop(){this.malop = malop;}
        public HocVien getHocvien(){return hocvien;}
        public void setHocvien(HocVien hocvien){this.hocvien = hocvien;}
        public LopHoc getLophoc(){return lophoc;}
        public void setLophoc(LopHoc lophoc){this.lophoc = lophoc;}

        // Hàm tinh giảm gia theo phần trăm
        public void apdungvoucher(double phantram)
        {
            if (phantram > 0 && phantram <= 100)
            {
                this.hocphichot = this.hocphichot * (1 - phantram / 100);
            }
        }
    }
}
