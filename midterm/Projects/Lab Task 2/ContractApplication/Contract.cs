using System;

namespace ContractApplication
{
    public class Contact
    {
        string personName;
        string personId;
        int age;
        string mobileNumber;
        char gender;

        public Contact(string personName, string personId, int age, string mobileNumber, char gender)
        {
            this.personName = personName;
            this.personId = personId;
            this.age = age;
            this.mobileNumber = mobileNumber;
            this.gender = gender;
        }

        public void showPersonInfo()
        {
            Console.WriteLine("Person Name: " + this.personName
                    + "\n person Id: " + this.personId
                    + "\n age: " + this.age + "\n mobileNumber: " + this.mobileNumber + "\n gender: " + this.gender);
        }

        public static int Main(string[] args)
        {
            Contact myContact = new Contact("Student One", "1001", 25, "0187635648", 'F');
            myContact.showPersonInfo();

            return 0;

        }
    }
}
