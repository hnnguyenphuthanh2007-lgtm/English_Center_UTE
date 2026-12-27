using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    public class KhoaHoc
    {
        private string makh;    //PK
        private string tenkh;
        private double hocphi;
        private string thoiluong;

        private string mact;    // FK

        private ChuongTrinh chuongtrinh;

        //
        public KhoaHoc(string makh, string tenkh,
            double hocphi, string thoiluong, string mact)
        {
            this.makh = makh;
            this.tenkh = tenkh;
            this.hocphi = hocphi;
            this.thoiluong = thoiluong;
            this.mact = mact;
        }
        //
        public string getMakh()     {return makh;}
        public void setMakh()       {this.makh = makh;}
        public string getTenkh()    {return tenkh;}
        public void setTenkh()      {this.tenkh = tenkh;}
        public double getHocphi()   {return hocphi;}
        public void setHocphi()     {this.hocphi = hocphi;}
        public string getThoiluong()    {return thoiluong;}
        public void setThoiluong()  {this.thoiluong = thoiluong;}
        public string getMact()     {return mact;}
        public void setMact()       {this.mact = mact;}
        public ChuongTrinh getChuongtrinh() {return chuongtrinh;}
        public void setChuongtrinh(ChuongTrinh chuongtrinh) {this.chuongtrinh = chuongtrinh;}
    }
}
