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
    interface IMenuRepository
    {
        bool Save(MenuEntity er);
        bool Delete(string MenuId);

        DataTable Search(String Name);

        DataTable GetAll();

        MenuEntity MyProfileLoad(String u);

        MenuEntity ConvertToEntity(DataRow row);

        string AutoLoadMenuId();


    }
}
