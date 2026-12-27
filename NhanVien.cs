using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    public class NhanVien
    {
        private string manv; // PK: khoa chinh
        private string hoten;
        private string chucvu;
        private string email;       // Ở lóp này chưa dùng tới khóa ngoài        
        public NhanVien(string manv, string hoten,
            string chucvu, string email)
        {
            this.manv = manv;
            this.hoten = hoten;
            this.chucvu = chucvu;
            this.email = email;
        }
        // { get; set; }: tạo ra các hàng get và hàm set cho từng thuộc tính 
        public string getManv()     { return manv;}
        public void setManv()       { this.manv = manv;}
        public string getHoten()    { return hoten;}
        public void setHoten()      { this.hoten = hoten;}
        public string getChucvu()   { return chucvu;}
        public void setChucvu()     { this.chucvu = chucvu;}
        public string getEmail()    { return email;}
        public void setEmail()      { this.email = email;}
    }
}
