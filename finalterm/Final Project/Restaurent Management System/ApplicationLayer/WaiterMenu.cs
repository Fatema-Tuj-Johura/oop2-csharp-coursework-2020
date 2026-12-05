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
    public partial class WaiterMenu : MetroFramework.Forms.MetroForm

    {
        MenuRepository mr = new MenuRepository();
        WaiterDashboard wd;
        public WaiterMenu(WaiterDashboard wd)
        {
            InitializeComponent();
            this.wd = wd;
        }

        private void PopulateGridApetizer()
        {
            this.dgvApetizer.AutoGenerateColumns = false;
            this.dgvApetizer.DataSource = mr.GetApetizer();
            this.dgvApetizer.Refresh();
            this.dgvApetizer.ClearSelection();
        }

        private void PopulateGridDessert()
        {
            this.dgvDessert.AutoGenerateColumns = false;
            this.dgvDessert.DataSource = mr.GetDessert();
            this.dgvDessert.Refresh();
            this.dgvDessert.ClearSelection();
        }

        private void PopulateGridMainCourse()
        {
            this.dgvMainCourse.AutoGenerateColumns = false;
            this.dgvMainCourse.DataSource = mr.GetMainCourse();
            this.dgvMainCourse.Refresh();
            this.dgvMainCourse.ClearSelection();
        }

        private void PopulateGridBeverage()
        {
            this.dgvBeverage.AutoGenerateColumns = false;
            this.dgvBeverage.DataSource = mr.GetBeverage();
            this.dgvBeverage.Refresh();
            this.dgvBeverage.ClearSelection();
        }

        private void tileBack_Click_1(object sender, EventArgs e)
        {
            wd.Show();
            this.Close();
        }

        private void WaiterMenu_Load_1(object sender, EventArgs e)
        {
            PopulateGridApetizer();
            PopulateGridBeverage();
            PopulateGridDessert();
            PopulateGridMainCourse();
        }
    }
}
