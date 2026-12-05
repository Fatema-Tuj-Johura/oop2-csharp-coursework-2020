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
    interface IWaiterRepository
    {
        bool Save(WaiterEntity er);
        bool Delete(string WaiterId);

        DataTable Search(String Name);

        DataTable GetAll();

        WaiterEntity MyProfileLoad(String u);

        WaiterEntity ConvertToEntity(DataRow row);

        string AutoLoadWaiterId();


    }
}
