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
    public partial class FoodForm : Form
    {
        private int _currentCategoryID;
        public FoodForm()
        {
            InitializeComponent();
        }

        public void LoadFood(int categoryID)
        {
            _currentCategoryID = categoryID;

            string connectionString = "server=PC804\\SQLEXPRESS; database = RestaurantManagement; Integrated Security = true; ";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText = "Select Name from Category where ID = " + categoryID;
            
            sqlConnection.Open();

            string catName = sqlCommand.ExecuteScalar().ToString();
            this.Text = "Danh sách các món ăn thuộc nhóm: " + catName;

            sqlCommand.CommandText = "Select * from Food where FoodCategoryID = " + categoryID;

            SqlDataAdapter da = new SqlDataAdapter(sqlCommand);

            DataTable dt = new DataTable("Food");
            da.Fill(dt);
            dgvFood.DataSource = dt;

            dgvFood.ReadOnly = false;
            dgvFood.AllowUserToAddRows = true;
            dgvFood.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFood.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvFood.Columns["Column1"] != null)
                dgvFood.Columns["Column1"].ReadOnly = true;
            if (dgvFood.Columns["Column4"] != null)
                dgvFood.Columns["Column4"].ReadOnly = true;

            sqlConnection.Close();
            sqlConnection.Dispose();
            da.Dispose();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database = RestaurantManagement; Integrated Security = true; ";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            sqlConnection.Open();

            try
            {
                int success = 0;

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Food WHERE FoodCategoryID = " + _currentCategoryID, sqlConnection);
                DataTable oldData = new DataTable();
                da.Fill(oldData);

                foreach (DataGridViewRow row in dgvFood.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    string idStr = Convert.ToString(row.Cells["Column1"].Value);
                    string name = Convert.ToString(row.Cells["Column2"].Value)?.Trim();
                    string unit = Convert.ToString(row.Cells["Column3"].Value)?.Trim();
                    string priceStr = Convert.ToString(row.Cells["Column5"].Value);
                    string notes = Convert.ToString(row.Cells["Column6"].Value)?.Trim();

                    if (string.IsNullOrWhiteSpace(name))
                        continue;

                    int price;
                    int.TryParse(priceStr, out price);

                    SqlCommand sqlCommand = sqlConnection.CreateCommand();

                    if (string.IsNullOrEmpty(idStr))
                    {
                        sqlCommand.CommandText = "Insert into Food (Name, Unit, FoodCategoryID, Price, Notes) " +
                            "values (N'" + name + "', N'" + unit + "', " + _currentCategoryID + ", " + price + ", N'" + notes + "')";
                        success += sqlCommand.ExecuteNonQuery();
                    }
                    else
                    {
                        DataRow[] found = oldData.Select("ID = " + idStr);
                        if (found.Length > 0)
                        {
                            DataRow old = found[0];
                            string oldName = old["Name"].ToString().Trim();
                            string oldUnit = old["Unit"].ToString().Trim();
                            string oldNotes = old["Notes"].ToString().Trim();
                            int oldPrice = Convert.ToInt32(old["Price"]);

                            bool changed = (oldName != name) || (oldUnit != unit) || (oldNotes != notes) || (oldPrice != price);

                            if (changed) 
                            {
                                sqlCommand.CommandText = "Update Food set " +
                                                        "Name = N'" + name + "', " +
                                                        "Unit = N'" + unit + "', " +
                                                        "Price = " + price + ", " +
                                                        "Notes = N'" + notes + "' " +
                                                        "where ID = " + idStr;
                                success += sqlCommand.ExecuteNonQuery();
                            } 
                        } 
                    }
                }
                MessageBox.Show("Đã lưu thành công " + success + " dòng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadFood(_currentCategoryID);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                sqlConnection.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFood.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn món ăn cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirm = MessageBox.Show("Bạn có chắc muốn xóa món ăn này?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.Yes)
            {
                string connectionString = "server=PC804\\SQLEXPRESS; database = RestaurantManagement; Integrated Security = true; ";
                SqlConnection sqlConnection = new SqlConnection(connectionString);
                sqlConnection.Open();

                try
                {
                    foreach (DataGridViewRow row in dgvFood.SelectedRows)
                    {
                        if (row.IsNewRow)
                            continue;

                        string id = row.Cells["Column1"].Value.ToString();
                        SqlCommand sqlCommand = sqlConnection.CreateCommand();
                        sqlCommand.CommandText = "DELETE FROM Food WHERE ID = " + id;
                        sqlCommand.ExecuteNonQuery();
                    }
                    MessageBox.Show("Đã xóa thành công!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadFood(_currentCategoryID);
                }
                catch (Exception ex) 
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
                finally
                {
                    sqlConnection.Close();
                }
            }
        }

        private void dgvFood_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.ColumnIndex == dgvFood.Columns["Column1"].Index || e.ColumnIndex == dgvFood.Columns["Column4"].Index)
                e.Cancel = true;
        }

        private void dgvFood_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;
            if (e.ColumnIndex == dgvFood.Columns["Column1"].Index)
                MessageBox.Show("Không được chỉnh sửa cột 'Mã món'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            else if (e.ColumnIndex == dgvFood.Columns["Column4"].Index)
                MessageBox.Show("Không được chỉnh sửa cột 'Mã nhóm'!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}