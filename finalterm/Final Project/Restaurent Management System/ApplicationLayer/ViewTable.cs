using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Restaurent_Management_System.RepositoryLayer;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class ViewTable : MetroFramework.Forms.MetroForm
    {
        TableRepository tr = new TableRepository();
        ChefDashboard md;
        public ViewTable(ChefDashboard md)
        {
            InitializeComponent();
            this.md = md;
        }

        private void PopulateGridView()
        {
            this.dgvTable.AutoGenerateColumns = false;
            this.dgvTable.DataSource = tr.GetTable();
            this.dgvTable.Refresh();
            this.dgvTable.ClearSelection();
        }


        private void tileBack_Click_1(object sender, EventArgs e)
        {
            md.Show();
            this.Close();
        }

        private void ViewTable_Load_1(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
}
