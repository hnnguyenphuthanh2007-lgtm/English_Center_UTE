using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;

namespace English_Center_UTE
{
    public class ChuongTrinh
    {
        private string mact;
        private string tenct;
        private string motact;
        // 
        public ChuongTrinh(string mact, string tenct, string motact)
        {
            this.mact = mact;
            this.tenct = tenct;
            this.motact = motact;
        }
        // { get; set; }
        public string getMact(){return mact;}
        public void setMact(){this.mact = mact;}
        public string getTenct(){return tenct;}
        public void setTenct(){this.tenct = tenct;}
        public string getMotoct(){return motact;}
        public void setMotoct(){this.motact = motact;}
    }
}
