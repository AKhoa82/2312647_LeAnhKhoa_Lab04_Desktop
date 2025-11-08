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
    public partial class BillsForm : Form
    {
        public BillsForm()
        {
            InitializeComponent();
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dtpFrom.Value.Date > dtpTo.Value.Date)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            } 
                
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText =
                "SELECT ID, Name, TableID, Amount, Discount, Tax, Status, CheckoutDate, Account " +
                "FROM Bills " +
                "WHERE (CheckoutDate BETWEEN @from AND @to) OR CheckoutDate IS NULL";

            sqlCommand.Parameters.Add("@from", SqlDbType.SmallDateTime).Value = dtpFrom.Value.Date;
            sqlCommand.Parameters.Add("@to", SqlDbType.SmallDateTime).Value = dtpTo.Value.Date.AddDays(1).AddSeconds(-1);

            sqlConnection.Open();
            SqlDataReader reader = sqlCommand.ExecuteReader();

            DisplayBills(reader);

            sqlConnection.Close();
        }

        private void DisplayBills(SqlDataReader reader)
        {
            lvBills.Items.Clear();

            double tongTien = 0;
            double tongGiamPhanTram = 0;
            double tongThue = 0;
            double tongThucThu = 0;

            while (reader.Read())
            {
                ListViewItem item = new ListViewItem(reader["ID"].ToString());
                lvBills.Items.Add(item);

                double amount = Convert.ToDouble(reader["Amount"]);
                double discountPercent = Convert.ToDouble(reader["Discount"]);
                double tax = Convert.ToDouble(reader["Tax"]);
                bool status = reader["Status"].ToString() == "True";

                // Hiển thị
                item.SubItems.Add(reader["Name"].ToString());
                item.SubItems.Add(reader["TableID"].ToString());
                item.SubItems.Add(amount.ToString("N0"));
                item.SubItems.Add(discountPercent + " %");
                item.SubItems.Add(tax.ToString("N0"));
                item.SubItems.Add(status ? "Đã TT" : "Chưa TT");
                item.SubItems.Add(reader["CheckoutDate"] == DBNull.Value ? "" : Convert.ToDateTime(reader["CheckoutDate"]).ToString("dd/MM/yyyy"));
                item.SubItems.Add(reader["Account"].ToString());

                // Cộng dồn
                tongTien += amount;
                tongGiamPhanTram += discountPercent;
                tongThue += tax;

                // Tính thực thu cho từng hóa đơn
                tongThucThu += (amount - (amount * discountPercent / 100)) + tax;
            }

            lblTongTien.Text = $"Tổng tiền: {tongTien:N0}";
            lblGiamGia.Text = $"Giảm giá: {tongGiamPhanTram:N0} %";
            lblThue.Text = $"Thuế: {tongThue:N0}";
            lblThucThu.Text = $"Thực thu: {tongThucThu:N0} đ";
        }

        private void lvBills_DoubleClick(object sender, EventArgs e)
        {
            if (lvBills.SelectedItems.Count == 0)
                return;

            int billID = int.Parse(lvBills.SelectedItems[0].Text);

            BillDetailsForm detailsForm = new BillDetailsForm();
            detailsForm.LoadBillDetail(billID);
            detailsForm.ShowDialog();
        }
    }
}
