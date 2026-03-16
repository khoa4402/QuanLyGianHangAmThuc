using System;
using System.Collections.Generic; // Dòng này cực kỳ quan trọng để hiểu List

namespace QuanLyGianHangAmThuc
{
    public class MonAnBUS
    {
        MonAnDAL dal = new MonAnDAL();

        public List<MonAnDTO> LayDanhSach()
        {
            return dal.LayDanhSachMonAn();
        }
    }
}