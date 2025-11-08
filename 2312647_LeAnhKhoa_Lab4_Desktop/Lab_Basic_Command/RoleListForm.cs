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
    public partial class RoleListForm : Form
    {
        private string accountName;

        public RoleListForm(string accName)
        {
            InitializeComponent();
            this.accountName = accName;
        }

        private void RoleListForm_Load(object sender, EventArgs e)
        {
            lblTitle.Text = $"DANH SÁCH VAI TRÒ CỦA: {accountName}";
            LoadRoleList();
        }

        private void LoadRoleList()
        {
            string connectionString = "server=.; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText =
                "SELECT r.RoleName AS [Tên vai trò], ra.Actived AS [Kích hoạt], ra.Notes AS [Ghi chú] " +
                "FROM RoleAccount ra " +
                "JOIN Role r ON ra.RoleID = r.ID " +
                "WHERE ra.AccountName = @AccountName";

            sqlCommand.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;

            SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvRoles.DataSource = dt;
            dgvRoles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRoles.ReadOnly = true;
            dgvRoles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            sqlConnection.Close();
            sqlConnection.Dispose();
            da.Dispose();
        }
    }
}
