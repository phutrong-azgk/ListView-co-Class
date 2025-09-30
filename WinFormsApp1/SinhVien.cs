using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class SinhVien
    {
        public string MaSV { get; set; }
        public string HoTen { get; set; }
        public string GioiTinh { get; set; }
        public string NgoaiNgu { get; set; }
        public string DanToc { get; set; }
        public SinhVien()
        {
            MaSV = "";
            HoTen="";
            GioiTinh = "";
            NgoaiNgu = "";
            DanToc = "";
        }
        public SinhVien(string maSV, string hoTen, string gioiTinh, string ngoaiNgu, string danToc)
        {
            MaSV = maSV;
            HoTen = hoTen;
            GioiTinh = gioiTinh;
            NgoaiNgu = ngoaiNgu;
            DanToc = danToc;
        }
        
    }
}
