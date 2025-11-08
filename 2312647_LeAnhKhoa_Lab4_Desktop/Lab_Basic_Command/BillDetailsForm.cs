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
    public partial class BillDetailsForm : Form
    {
        public BillDetailsForm()
        {
            InitializeComponent();
        }

        public void LoadBillDetail(int invoiceID)
        {
            string connectionString = "server=PC804\\SQLEXPRESS; database=RestaurantManagement; Integrated Security=true;";
            SqlConnection sqlConnection = new SqlConnection(connectionString);
            SqlCommand sqlcCommand = sqlConnection.CreateCommand();

            sqlcCommand.CommandText =
                "SELECT bd.ID, bd.InvoiceID, f.Name AS FoodName, bd.Quantity, f.Unit, f.Price, " +
                "(bd.Quantity * f.Price) AS Total " +
                "FROM BillDetails bd " +
                "JOIN Food f ON bd.FoodID = f.ID " +
                "WHERE bd.InvoiceID = @invoiceID";

            sqlcCommand.Parameters.Add("@invoiceID", SqlDbType.Int).Value = invoiceID;

            SqlDataAdapter da = new SqlDataAdapter(sqlcCommand);
            DataTable dt = new DataTable();
            da.Fill(dt);

            dgvBillDetails.DataSource = dt;

            sqlConnection.Close();
            sqlConnection.Dispose();
            da.Dispose();
        }
    }
}
