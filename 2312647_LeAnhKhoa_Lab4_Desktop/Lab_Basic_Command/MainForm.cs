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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadTableList();
        }

        private void LoadTableList()
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection connection = new SqlConnection(connectionString);

            try
            {
                connection.Open();

                // Lấy thông tin bàn
                SqlCommand command = new SqlCommand("SELECT ID, Name, Status, Capacity FROM [Table]", connection);
                SqlDataReader reader = command.ExecuteReader();

                flowLayoutPanelTables.Controls.Clear();

                while (reader.Read())
                {
                    int id = Convert.ToInt32(reader["ID"]);
                    string name = reader["Name"].ToString();
                    int status = Convert.ToInt32(reader["Status"]);
                    int capacity = Convert.ToInt32(reader["Capacity"]);

                    // Tạo usercontrol bàn
                    ucTable table = new ucTable();
                    table.TableID = id;
                    table.LoadTable(name, status, capacity);

                    // Gắn context menu (menu chuột phải)
                    table.ContextMenuStrip = contextMenuStripTable;

                    flowLayoutPanelTables.Controls.Add(table);
                }

                reader.Close();
                connection.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách bàn: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReload_Click(object sender, EventArgs e)
        {
            LoadTableList();
        }

        private void menuViewCurrentBill_Click(object sender, EventArgs e)
        {
            if (contextMenuStripTable.SourceControl is ucTable selectedTable)
            {
                int tableID = selectedTable.TableID;

                // Lấy hóa đơn hiện tại (chưa thanh toán) của bàn
                string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandText = "SELECT TOP 1 ID FROM Bills WHERE TableID = @tableID AND Status = 0";
                    cmd.Parameters.AddWithValue("@tableID", tableID);

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                    {
                        int billID = Convert.ToInt32(result);

                        // Mở form xem chi tiết hóa đơn
                        BillDetailsForm detailsForm = new BillDetailsForm();
                        detailsForm.LoadBillDetail(billID);
                        detailsForm.ShowDialog();
                    }
                    else
                    {
                        MessageBox.Show("Bàn này chưa có hóa đơn hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void menuDeleteTable_Click(object sender, EventArgs e)
        {
            if (contextMenuStripTable.SourceControl is ucTable selectedTable)
            {
                int tableID = selectedTable.TableID;

                DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa bàn này không?",
                                                      "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = conn.CreateCommand();
                        cmd.CommandText = "DELETE FROM [Table] WHERE ID = @id";
                        cmd.Parameters.AddWithValue("@id", tableID);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Đã xóa bàn thành công!");
                    LoadTableList();
                }
            }
        }

        private void menuViewBills_Click(object sender, EventArgs e)
        {
            BillsForm billsForm = new BillsForm();
            billsForm.ShowDialog();
        }

        private void menuViewLogs_Click(object sender, EventArgs e)
        {
            BillLog f = new BillLog();
            f.ShowDialog();
        }

        private void btnAddTable_Click(object sender, EventArgs e)
        {
            AddTable frm = new AddTable();
            if (frm.ShowDialog() == DialogResult.OK)
                LoadTableList();
        }

        public void OpenUpdateTableForm(int tableID)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection connection = new SqlConnection(connectionString);

            SqlCommand cmd = connection.CreateCommand();
            connection.Open();

            cmd.CommandText = "SELECT Name, Capacity FROM [Table] WHERE ID = @id";

            cmd.Parameters.AddWithValue("@id", tableID);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                string name = reader["Name"].ToString();
                int capacity = Convert.ToInt32(reader["Capacity"]);

                AddTable frm = new AddTable();
                frm.Text = "Cập nhật bàn";
                frm.SetEditMode(tableID, name, capacity);

                if (frm.ShowDialog() == DialogResult.OK)
                    LoadTableList();
            }
            reader.Close();
            connection.Close();
        }
    }
}