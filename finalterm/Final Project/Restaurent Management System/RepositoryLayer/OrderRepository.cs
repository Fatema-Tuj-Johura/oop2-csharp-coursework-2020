using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Restaurent_Management_System.DataLayer;
using Restaurent_Management_System.EntityLayer;
using Restaurent_Management_System.ApplicationLayer;

namespace Restaurent_Management_System.RepositoryLayer
{
    class OrderRepository
    {
        public DataTable Search(String Name)
        {
            try
            {
                string query = "select * from OrderData Where AppId = '" + Name + "';";
                var dt = DataAccess.GetDataTable(query);
                return dt;
            }
            catch (Exception exception)
            {
                return null;
            }
        }
        public DataTable GetAll()
        {

            try
            {
                string query = "select * from OrderData;";
                var dt = DataAccess.GetDataTable(query);
                return dt;
            }
            catch (Exception exception)
            {
                return null;
            }
        }

        public DataTable GetAllWaiter()
        {

            try
            {
                string query = "select * from OrderData where Status = 'Prepared';";
                var dt = DataAccess.GetDataTable(query);
                return dt;
            }
            catch (Exception exception)
            {
                return null;
            }
        }
        public DataTable GetAllChef()
        {

            try
            {
                string query = "select * from OrderData where Status = 'Placed';";
                var dt = DataAccess.GetDataTable(query);
                return dt;
            }
            catch (Exception exception)
            {
                return null;
            }
        }
        public bool Delete(string OrderId)
        {
            string query = "delete from OrderData where AppId = '" + OrderId + "'";
            int count = DataAccess.ExecuteQuery(query);
            if (count == 1)
                return true;
            else
                return false;
        }

        public void OrderPlaced()
        {

        }


    }
}
