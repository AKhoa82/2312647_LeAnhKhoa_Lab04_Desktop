using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab_Basic_Command
{
    public partial class ucTable : UserControl
    {
        public int TableID {  get; set; }

        public ucTable()
        {
            InitializeComponent();
        }

        public void LoadTable(string name, int status, int capacity)
        {
            lblTableName.Text = name;
            lblStatus.Text = status == 0 ? "Trạng thái: Trống" : "Trạng thái: Có khách";
            lblCapacity.Text = "Sức chứa: " + capacity;

            if (status == 0)
            {
                panelMain.BackColor = Color.LightGray;
                pictureBoxTable.BackColor = Color.LightGray;
                pictureBoxTable.ForeColor = Color.LightGray;
                lblTableName.ForeColor = Color.Gray;
                lblStatus.ForeColor = Color.Gray;
                lblCapacity.ForeColor = Color.Gray;
            }
            else
            {
                panelMain.BackColor = Color.White;
                pictureBoxTable.BackColor = Color.White;
                pictureBoxTable.Enabled = true;
                lblTableName.ForeColor = Color.Black;
                lblStatus.ForeColor = Color.Black;
                lblCapacity.ForeColor = Color.Black;
            }
        }

        private void pictureBoxTable_DoubleClick(object sender, EventArgs e)
        {
            MainForm main = this.FindForm() as MainForm;
            if (main != null)
                main.OpenUpdateTableForm(this.TableID);
        }
    }
}
