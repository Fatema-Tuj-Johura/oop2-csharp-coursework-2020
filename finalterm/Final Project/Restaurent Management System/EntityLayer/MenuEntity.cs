using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restaurent_Management_System.DataLayer;
using Restaurent_Management_System.ApplicationLayer;
using Restaurent_Management_System.RepositoryLayer;
using Restaurent_Management_System.EntityLayer;

namespace Restaurent_Management_System.EntityLayer
{
    class MenuEntity
    {
        private string menuId;
        private string menuName;
        private string menuCategory;
       
        private string menuPrice;

        public string MenuId
        {
            get { return menuId; }
            set { menuId = value; }
        }
        public string MenuIdGenerate
        {
            get { return menuIdGenerate; }
            set { menuIdGenerate = "F-" + value.PadLeft(2, '0'); }
        }

        public string MenuName
        {
            get { return menuName; }
            set { menuName = value; }
        }
        public string MenuCategory
        {
            get { return menuCategory; }
            set { menuCategory = value; }
        }

        public string MenuPrice
        {
            get { return menuPrice; }
            set { menuPrice = value; }
        }





    }
}
