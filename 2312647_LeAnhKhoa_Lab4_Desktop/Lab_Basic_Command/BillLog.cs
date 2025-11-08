using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_Basic_Command
{
    public partial class BillLog : Form
    {
        public BillLog()
        {
            InitializeComponent();
            LoadSummary();
        }

        private void LoadSummary()
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection conn = new SqlConnection(connectionString);

            SqlCommand cmd = conn.CreateCommand();

            conn.Open();

            cmd.CommandText = @"SELECT 
                                    COUNT(*) AS SoLuongHD,
                                    SUM(Amount) AS TongTien,
                                    SUM(Amount * Discount / 100) AS TongGiamGia,
                                    SUM(Tax) AS TongThue,
                                    SUM((Amount - (Amount * Discount / 100)) + Tax) AS TongThucThu
                                FROM Bills";

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read()) 
            {
                lblSoLuong.Text = $"Số lượng hóa đơn: {reader["SoLuongHD"]}";
                lblTongTien.Text = $"Tổng tiền: {FormatCurrency(reader["TongTien"])}";
                lblGiamGia.Text = $"Tổng giảm giá: {FormatCurrency(reader["TongGiamGia"])}";
                lblThue.Text = $"Tổng thuế: {FormatCurrency(reader["TongThue"])}";
                lblThucThu.Text = $"Tổng thực thu: {FormatCurrency(reader["TongThucThu"])}";
            }
            reader.Close();
            conn.Close();
        }

        private string FormatCurrency(object value)
        {
            if (value == DBNull.Value || value == null)
                return "0 đ";
            double v = Convert.ToDouble(value);
            return $"{v:N0} đ";
        }
    }
}
