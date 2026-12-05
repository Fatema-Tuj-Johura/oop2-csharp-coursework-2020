using Restaurent_Management_System.RepositoryLayer;
using System;

namespace Restaurent_Management_System.ApplicationLayer
{
    public partial class ViewWaiters : MetroFramework.Forms.MetroForm

    {
        WaiterDashboard md;
        WaiterRepository wr = new WaiterRepository();
        public ViewWaiters(WaiterDashboard md)
        {
            InitializeComponent();
            this.md = md;
            PopulateGridView();
        }

        private void PopulateGridView()
        {
            this.dgvWaiter.AutoGenerateColumns = false;
            this.dgvWaiter.DataSource = wr.GetAll();
            this.dgvWaiter.Refresh();
            this.dgvWaiter.ClearSelection();
        }

        private void SearchGridView(String Name)
        {
            this.dgvWaiter.AutoGenerateColumns = false;
            this.dgvWaiter.DataSource = wr.Search(Name);
            this.dgvWaiter.Refresh();
            this.dgvWaiter.ClearSelection();
        }

        private void mtEmployeeSearch_Click_1(object sender, EventArgs e)
        {
            if (txtSearch.Text == "")
            {
                PopulateGridView();
            }
            else
            {
                SearchGridView(txtSearch.Text);
            }
        }

        private void tileBack_Click_1(object sender, EventArgs e)
        {
            md.Show();
            this.Close();
        }

        private void ViewWaiters_Load_1(object sender, EventArgs e)
        {
            PopulateGridView();
        }
    }
}

