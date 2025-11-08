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
    public partial class AddTable : Form
    {
        private bool isEditMode = false;
        private int editingTableID = -1;

        public AddTable()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string capStr = txtCapacity.Text.Trim();

            if (name == "")
            {
                MessageBox.Show("Vui lòng nhập tên bàn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(capStr, out int capacity))
            {
                MessageBox.Show("Sức chứa phải là số nguyên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection conn = new SqlConnection(connectionString);

            SqlCommand cmd = conn.CreateCommand();
            conn.Open();

            if (isEditMode) 
            {
                cmd.CommandText = "UPDATE [Table] Set Name=@name, Capacity=@capacity where ID=@id";
                cmd.Parameters.AddWithValue("@id", editingTableID);
            }    
            else
                cmd.CommandText = "INSERT INTO [Table](Name, Status, Capacity) VALUES (@name, 0, @capacity)";

            cmd.Parameters.AddWithValue("@name", name);
            cmd.Parameters.AddWithValue("@capacity", capacity);
            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show(isEditMode ? "Cập nhật bàn thành công!" : "Thêm bàn mới thành công!");
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public void SetEditMode(int tableID, string name, int capacity)
        {
            isEditMode = true;
            editingTableID = tableID;
            txtName.Text = name;
            txtCapacity.Text = capacity.ToString();
        }
    }
}
