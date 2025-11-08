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
    public partial class AccountManager : Form
    {
        public AccountManager()
        {
            InitializeComponent();
        }

        private void LoadAccountList()
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText =
                "SELECT a.AccountName, a.Password, a.FullName, a.Email, a.Tell, a.DateCreated, " +
                "ISNULL(ra.Actived, 0) AS Actived " +
                "FROM Account a " +
                "LEFT JOIN RoleAccount ra ON a.AccountName = ra.AccountName";

            SqlDataAdapter da = new SqlDataAdapter(sqlCommand);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dt.Columns.Add("MaskedPassword", typeof(string));
            foreach (DataRow row in dt.Rows)
            {
                string pass = row["Password"].ToString();
                row["MaskedPassword"] = new string('*', pass.Length);
            }

            dgvAccounts.AutoGenerateColumns = false;

            dgvAccounts.DataSource = dt;

            sqlConnection.Close();
            sqlConnection.Dispose();
            da.Dispose();
        }

        private void AddAccount(string accountName, string password, string fullName, string email, string tell, DateTime dateCreated, int actived)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();


            sqlCommand.CommandText =
                "INSERT INTO Account (AccountName, Password, FullName, Email, Tell, DateCreated) " +
                "VALUES (@AccountName, @Password, @FullName, @Email, @Tell, @DateCreated)";
            sqlCommand.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;
            sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = password;
            sqlCommand.Parameters.Add("@FullName", SqlDbType.NVarChar, 1000).Value = fullName;
            sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 1000).Value = email;
            sqlCommand.Parameters.Add("@Tell", SqlDbType.NVarChar, 200).Value = tell;
            sqlCommand.Parameters.Add("@DateCreated", SqlDbType.SmallDateTime).Value = dateCreated;

            sqlConnection.Open();
            sqlCommand.ExecuteNonQuery();

            SqlCommand roleCmd = sqlConnection.CreateCommand();
            roleCmd.CommandText =
                "INSERT INTO RoleAccount (AccountName, RoleID, Actived) " +
                "VALUES (@AccountName, 1, @Actived)";
            roleCmd.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;
            roleCmd.Parameters.Add("@Actived", SqlDbType.Bit).Value = actived;
            roleCmd.ExecuteNonQuery();

            sqlConnection.Close();
            sqlConnection.Dispose();
        }

        private void UpdateAccount(string accountName, string password, string fullName, string email, string tell, int actived)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText =
                "UPDATE Account SET Password = @Password, FullName = @FullName, " +
                "Email = @Email, Tell = @Tell WHERE AccountName = @AccountName";
            sqlCommand.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = password;
            sqlCommand.Parameters.Add("@FullName", SqlDbType.NVarChar, 1000).Value = fullName;
            sqlCommand.Parameters.Add("@Email", SqlDbType.NVarChar, 1000).Value = email;
            sqlCommand.Parameters.Add("@Tell", SqlDbType.NVarChar, 200).Value = tell;
            sqlCommand.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;

            sqlConnection.Open();
            sqlCommand.ExecuteNonQuery();

            SqlCommand roleCmd = sqlConnection.CreateCommand();
            roleCmd.CommandText =
                "IF EXISTS (SELECT 1 FROM RoleAccount WHERE AccountName = @AccountName) " +
                "UPDATE RoleAccount SET Actived = @Actived WHERE AccountName = @AccountName " +
                "ELSE INSERT INTO RoleAccount (AccountName, RoleID, Actived) VALUES (@AccountName, 1, @Actived)";
            roleCmd.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;
            roleCmd.Parameters.Add("@Actived", SqlDbType.Bit).Value = actived;
            roleCmd.ExecuteNonQuery();

            sqlConnection.Close();
            sqlConnection.Dispose();
        }

        private void ResetPassword(string accountName)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText = "UPDATE Account SET Password = N'123456' WHERE AccountName = @AccountName";

            sqlCommand.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;

            sqlConnection.Open();
            int rows = sqlCommand.ExecuteNonQuery();

            if (rows > 0)
                MessageBox.Show("Đặt lại mật khẩu mặc định thành công (123456).", "Thông báo");
            else
                MessageBox.Show("Không tìm thấy tài khoản.", "Lỗi");

            sqlConnection.Close();
            sqlConnection.Dispose();
        }

        private void DeactivateAccount(string accountName)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            sqlCommand.CommandText = "UPDATE RoleAccount SET Actived = 0 WHERE AccountName = @AccountName";

            sqlCommand.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;

            sqlConnection.Open();
            int rows = sqlCommand.ExecuteNonQuery();

            if (rows > 0)
                MessageBox.Show($"Đã vô hiệu hóa {rows} vai trò của tài khoản '{accountName}'.", "Thông báo");
            else
                MessageBox.Show("Tài khoản này chưa có vai trò nào để vô hiệu hóa.", "Thông báo");

            sqlConnection.Close();
            sqlConnection.Dispose();
        }

        private void btnResetPass_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count > 0)
            {
                string acc = dgvAccounts.SelectedRows[0].Cells[0].Value.ToString();
                ResetPassword(acc);
                LoadAccountList();
            }
        }

        private void tsmiDelete_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count > 0)
            {
                string acc = dgvAccounts.SelectedRows[0].Cells[0].Value.ToString();
                DeactivateAccount(acc);
                LoadAccountList();
            }
        }

        private void tsmiRoles_Click(object sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count > 0)
            {
                string acc = dgvAccounts.SelectedRows[0].Cells[0].Value.ToString();
                RoleListForm frm = new RoleListForm(acc);
                frm.ShowDialog();
            }
        }

        private void AccountManager_Load(object sender, EventArgs e)
        {
            LoadAccountList();
            dgvAccounts.AllowUserToAddRows = true;
            dgvAccounts.ReadOnly = false;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlCommand = sqlConnection.CreateCommand();

            foreach (DataGridViewRow row in dgvAccounts.Rows)
            {
                if (row.IsNewRow) continue;

                string accountName = row.Cells["Column1"].Value?.ToString();
                string fullName = row.Cells["Column2"].Value?.ToString();
                string email = row.Cells["Column3"].Value?.ToString();
                string tell = row.Cells["Column4"].Value?.ToString();

                DateTime dateCreated;
                if (!DateTime.TryParse(row.Cells["Column5"].Value?.ToString(), out dateCreated))
                    dateCreated = DateTime.Now;

                int actived = 0;
                if (row.Cells["Column6"].Value != DBNull.Value)
                    actived = Convert.ToBoolean(row.Cells["Column6"].Value) ? 1 : 0;

                string masked = row.Cells["Column7"].Value?.ToString();

                string password = "";
                var drv = row.DataBoundItem as DataRowView;
                if (drv != null)
                    password = drv["Password"].ToString();

                if (!string.IsNullOrEmpty(masked) && masked != new string('*', password?.Length ?? 0))
                    password = masked;

                sqlCommand.Parameters.Clear();
                sqlCommand.CommandText = "SELECT COUNT(*) FROM Account WHERE AccountName = @AccountName";
                sqlCommand.Parameters.Add("@AccountName", SqlDbType.NVarChar, 100).Value = accountName;

                sqlConnection.Open();
                int count = (int)sqlCommand.ExecuteScalar();
                sqlConnection.Close();

                if (count == 0)
                    AddAccount(accountName, password, fullName, email, tell, dateCreated, actived);
                else
                    UpdateAccount(accountName, password, fullName, email, tell, actived);
            }

            sqlConnection.Dispose();
            sqlCommand.Dispose();

            MessageBox.Show("Đã lưu tất cả thay đổi!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadAccountList();
        }
    }
}