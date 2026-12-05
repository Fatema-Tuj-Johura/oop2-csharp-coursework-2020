using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Restaurent_Management_System.DataLayer;
using Restaurent_Management_System.EntityLayer;
using Restaurent_Management_System.RepositoryLayer;
using Restaurent_Management_System.ApplicationLayer;

namespace Restaurent_Management_System.RepositoryLayer
{
    interface IAdminRepository
    {
        bool Save(AdminEntity r);

        bool Delete(string AdminId);

        DataTable Search(String Name);

        DataTable GetAll();





        AdminEntity MyProfileLoad(string u);

        AdminEntity ConvertToEntity(DataRow row);

        string AutoLoadAdminId();
    }
}
