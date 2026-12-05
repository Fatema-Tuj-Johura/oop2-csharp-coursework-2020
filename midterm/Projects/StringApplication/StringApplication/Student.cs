using System;

namespace StringApplication
{
    class student
    {
        private string name;
        private string id;
        private string depertment;
        private float cgpa;

        public void setName(string na) { name = na; }
        
        public void setId(string i) { id = i; }
        
        public void setDepertment(string dept) { depertment = dept; }
        
        public void setCgpa(float cg) { cgpa = cg; }
        public string getName() { return name; }
        public string getId() { return id; }
        public string getDepertment() { return depertment; }
        public float getCgpa() { return cgpa; }

        public void Showinfo()
        {
            Console.WriteLine("Name is : {0}; ID: {1}; Dept: {2}; CGPA: {3}", getName(), getId(), getDepertment(), getCgpa());
        }
        static void Main(string[] args)
        {
            student s1 = new student();

            s1.setName("Student One");
            s1.setId("1001");
            s1.setDepertment("CSE");
            s1.setCgpa(3.00f);
            s1.Showinfo();
           
        }
    }
}
