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
    interface IUserLoginRepository
    {
        bool UserLoginValidation(UserLoginEntity u);
    }
}

