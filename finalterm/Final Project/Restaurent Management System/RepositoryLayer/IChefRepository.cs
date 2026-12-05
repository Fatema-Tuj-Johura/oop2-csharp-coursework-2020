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
   interface IChefRepository
    {
        bool Save(ChefEntity er);
        bool Delete(string ManagerId);

        DataTable Search(String Name);
        DataTable GetAll();



        ChefEntity MyProfileLoad(String u);

        ChefEntity ConvertToEntity(DataRow row);

        string AutoLoadChefId();


    }
}
