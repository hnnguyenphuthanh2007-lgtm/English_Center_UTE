using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    public class GiaoVien
    {
        // cac thuoc tinh cua thuc the
        // GiaoVien(MaGV PK, HoTen, SoDienThoai, Email, ChuyenMon)
        private string magv;
        private string hoten;
        private string email;
        private string chuyenmon;
        public GiaoVien(string magv, string hoten,
            string email, string chuyenmon)
        {
            this.magv = magv;
            this.hoten = hoten;
            this.email = email;
            this.chuyenmon = chuyenmon;
        }
        // chuc naang
        public string getMagv()     {return magv;}
        public void setMagv()       {this.magv = magv;}
        public string getHoten()    {return hoten;}
        public void setHoten()      { this.hoten = hoten;}
        public string getChuyenmon(){return chuyenmon;}
        public void setChuyenmon()  {this.chuyenmon = chuyenmon;}
        public string getEmail()    {return email;}
        public void setEmail()      {this.email = email;}
    }
}
