using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;


namespace English_Center_UTE
{
    public class PhongHoc
    {
        // (MaPhong PK, TenPhong, SucChua, ViTri)
        private string maphong;
        private string tenphong;
        private int succhua;
        private string vitri;
        //
        public PhongHoc(string maphong, string tenphong,
            int succhua, string vitri)
        {
            this.maphong = maphong;
            this.tenphong = tenphong;
            this.succhua = succhua;
            this.vitri = vitri;
        }
        // chuc nang
        public string getMaphong()  { return maphong; }
        public void setMaphong()    { this.maphong = maphong; }
        public string getTenphong() { return tenphong;}
        public void setTenphong()   { this.tenphong = tenphong;}
        public int getSucchua()     { return succhua;}
        public void setSucchua()    { this.succhua = succhua;}
        public string getVitri()    { return vitri;}
        public void setVitri()      { this.vitri = vitri;}    
    }
}
