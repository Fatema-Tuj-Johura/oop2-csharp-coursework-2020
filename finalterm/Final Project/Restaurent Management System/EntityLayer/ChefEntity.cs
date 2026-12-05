using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Restaurent_Management_System.DataLayer;
//using Restaurant_Management.ApplicationLayer;
using Restaurent_Management_System.RepositoryLayer;
using Restaurent_Management_System.EntityLayer;

namespace Restaurent_Management_System.EntityLayer
{
    class ChefEntity
    {
        private string chefId;
        private string chefName;
        private string cPost;
        private string chefAddress;
        private string chefEmail;
        private string chefPhone;
        private string chefGender;
        private string chefDateOfBirth;
        private string chefJoiningDate;
        private string chefMaritalStatus;
        private string chefBloodGroup;
        private string chefSalary;
        private string chefIdGenerate;

        public string ChefId
        {
            get { return chefId; }
            set { chefId = value; }
        }
        public string ChefIdGenerate
        {
            get { return chefIdGenerate; }
            set { chefIdGenerate = "C-" + value.PadLeft(2, '0'); }
        }

        public string CPost
        {
            get { return cPost; }
            set { cPost = value; }
        }

        public string ChefAddress
        {
            get { return chefAddress; }
            set { chefAddress = value; }
        }

        public string ChefDateOfBirth
        {
            get { return chefDateOfBirth; }
            set { chefDateOfBirth = value; }
        }
        public string ChefJoiningDate
        {
            get { return chefJoiningDate; }
            set { chefJoiningDate = value; }
        }

        public string ChefMaritalStatus
        {
            get { return chefMaritalStatus; }
            set { chefMaritalStatus = value; }
        }
        public string ChefBloodGroup
        {
            get { return chefBloodGroup; }
            set { chefBloodGroup = value; }
        }
        public string ChefName
        {
            get { return chefName; }
            set { chefName = value; }
        }
        public string ChefGender
        {
            get { return chefGender; }
            set { chefGender = value; }
        }

        public string ChefPhone
        {
            get { return chefPhone; }
            set { chefPhone = value; }
        }
        public string ChefEmail
        {
            get { return chefEmail; }
            set { chefEmail = value; }
        }

        public string ChefSalary
        {
            get { return chefSalary; }
            set { chefSalary = value; }
        }
    }
}
