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
    class ChefRepository : IChefRepository
    {
        public bool Save(ChefEntity er)
        {

                string query = "select * from Chef where appid = '" + er.ChefId + "'";
                var dt = DataAccess.GetDataTable(query);

                if (dt == null || dt.Rows.Count == 0)
                {
                    query = "Insert into Chef values ('" + er.ChefId + "','" + er.ChefName + "','" + er.ChefAddress + "','" + er.ChefEmail + "','" + er.ChefPhone + "','" + er.ChefGender + "','" + er.ChefDateOfBirth + "','" + er.ChefJoiningDate + "','" + er.ChefMaritalStatus + "','" + er.ChefBloodGroup + "','" + er.ChefSalary + "');";
                }
                else
                {
                    //query = "Update  Manager set Name = '" + er.ManagerName + "','" + er.ManagerAddress + "','" + er.ManagerEmail + "','" + er.ManagerPhone + "','" + er.ManagerGender + "','" + er.ManagerDateOfBirth + "','" + er.ManagerJoiningDate + "','" + er.ManagerMaritalStatus + "','" + er.ManagerBloodGroup + "','" + er.ManagerSalary + "' where appid = '" + er.ManagerId + "'";

                    query = "update Chef set Name = '" + er.ChefName + "', Address = '" + er.ChefAddress + "', Email = '" + er.ChefEmail + "', Phone = '" + er.ChefPhone + "', Gender = '" + er.ChefGender + "' ,Date_Of_Birth = '" + er.ChefDateOfBirth + "',Joining_Date = '" + er.ChefJoiningDate + "',Marital_Status = '" + er.ChefMaritalStatus + "', Blood_Group = '" + er.ChefBloodGroup + "',Salary = '" + er.ChefSalary + "' where AppId = '" + er.ChefId + "';";

                }

                int count = DataAccess.ExecuteQuery(query);

                if (count >= 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            
            
        }



        public bool Delete(string ChefId)
        {
            string query = "delete from Chef where AppId = '" + ChefId + "'";
            int count = DataAccess.ExecuteQuery(query);
            if (count == 1)
                return true;
            else
                return false;
        }

        public DataTable Search(String Name)
        {
            try
            {
                string query = "select * from Chef Where Name = '" +Name+ "';";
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
                string query = "select * from Chef;";
                var dt = DataAccess.GetDataTable(query);
                return dt;
            }
            catch (Exception exception)
            {
                return null;
            }
        }




        public ChefEntity MyProfileLoad(String u)
        {
            string sql = "select * from Chef where AppId = '" + u + "';";
            var ds = DataAccess.GetDataSet(sql);
            return this.ConvertToEntity(ds.Tables[0].Rows[0]);



        }

        public ChefEntity ConvertToEntity(DataRow row)
        {
            if (row == null)
            {
                return null;
            }
            var m = new ChefEntity();
            m.ChefId = row["AppId"].ToString();
            m.ChefName = row["Name"].ToString();
            m.ChefAddress = row["Address"].ToString();
            m.ChefBloodGroup = row["Blood_Group"].ToString();
            m.ChefDateOfBirth = row["Date_Of_Birth"].ToString();
            m.ChefEmail = row["Email"].ToString();
            m.ChefPhone = row["Phone"].ToString();
            m.ChefGender = row["Gender"].ToString();
            m.ChefMaritalStatus = row["Marital_Status"].ToString();
            m.ChefJoiningDate = row["Joining_Date"].ToString();
            m.ChefSalary = row["Salary"].ToString();
            return m;



        }
        public string AutoLoadChefId()
        {
            string id = "select isnull(max(cast(Id as int)),0)+1 from Chef";
            var dt = DataAccess.GetDataTable(id);
            string i = dt.Rows[0][0].ToString();
            return i;
        }

      
    }
}
