using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyThuVien
{
    internal class KetNoi
    {
        public static string strChuoi = @"Data Source=DESKTOP-6ESGLD5;Initial Catalog=QuanLyThuVien;Integrated Security=True";
        public static SqlConnection TaoKetNoi()
        {
            return new SqlConnection(strChuoi);
        }
    }
}
