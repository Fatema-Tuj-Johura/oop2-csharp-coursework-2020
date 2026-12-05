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
    public partial class AdminFinancial : MetroFramework.Forms.MetroForm
    {
        AdminDashboard ad;
        CartRepository cr = new CartRepository();
        public AdminFinancial(AdminDashboard ad)
        {
            InitializeComponent();
            this.ad = ad;
            PopulateGridView();
        }

        private void PopulateGridView()
        {
            this.dgvFinancial.AutoGenerateColumns = false;
            this.dgvFinancial.DataSource = cr.GetFinancial();
            this.dgvFinancial.Refresh();
            this.dgvFinancial.ClearSelection();
        }

        private void tileBack_Click_1(object sender, EventArgs e)
        {
            ad.Show();
            this.Close();
        }

        private void AdminFinancial_Load(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
}
