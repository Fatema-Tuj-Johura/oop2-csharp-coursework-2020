using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restaurent_Management_System.DataLayer;
using Restaurent_Management_System.EntityLayer;
using Restaurent_Management_System.ApplicationLayer;

namespace Restaurent_Management_System.RepositoryLayer
{
    class UserLoginRepository
    {
        public bool UserLoginValidation(UserLoginEntity u)
        {
            try
            {
                string sql = "select * from login where id = '" + u.UserId + "' and password = '" + u.UserPassword + "';";

                var ds = DataAccess.GetDataSet(sql);
                //MessageBox.Show(this.Ds.Tables[0].Rows.Count.ToString());
                // emp.EmployeeName = ds.Tables[0].Rows[0][1].ToString();
                if (ds.Tables[0].Rows.Count == 1)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }


        }
    }
}
