using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace QuanLyGianHangAmThuc
{
    public class MonAnDAL
    {
        // Dòng này phải nằm NGOÀI các hàm, nhưng TRONG class
        string connectionString = @"Data Source=PIPOT\KHOA;Initial Catalog=QuanLyAmThuc;Integrated Security=True;TrustServerCertificate=True";

        public List<MonAnDTO> LayDanhSachMonAn()
        {
            List<MonAnDTO> ds = new List<MonAnDTO>();
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM MonAn";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MonAnDTO mon = new MonAnDTO();
                            // Sửa lại cho đúng tên cột b đã đặt trong SQL
                            mon.MaMon = Convert.ToInt32(reader["MaMon"]);
                            mon.TenMon = reader["TenMon"].ToString();
                            mon.Gia = Convert.ToSingle(reader["Gia"]);
                            ds.Add(mon);
                        }
                    }
                }
            }
            return ds;
        }
    } // Phải có dấu này để đóng Class
} // Phải có dấu này để đóng Namespace