using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;


namespace English_Center_UTE
{
    public class HocVien
    {
        private string mahv;    //PK: khoa chinh
        private string hoten;
        private string ngaysinh;
        private string email;
        
        public HocVien(string mahv, string hoten,
            string ngaySinh, string email)
        {
            this.mahv = mahv;
            this.hoten = hoten;
            this.ngaysinh = ngaysinh;
            this.email = email;
            
        }

        // Chuc nang:
        public string getMahv()     {return mahv;}
        public void setMahv()       {this.mahv = mahv;}
        public string getHoten()    {return hoten;}
        public void setHoten()      {this.hoten = hoten;}
        public string getNgaysinh() { return ngaysinh;}
        public void setNgaysinh()   { this.ngaysinh = ngaysinh;}
        public string getEmail()    { return email;}
        public void setEmail()      {this.email = email;}  
    }
}
