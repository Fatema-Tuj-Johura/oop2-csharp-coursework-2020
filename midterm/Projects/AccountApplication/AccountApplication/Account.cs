using System;

namespace AccountApplication
{
    class Account
    {
        String accountName;
        String accountid;
        double balance;

        public void setAccountName( String AN)
        {
            accountName = AN;
        }
        public void setAccountId(String AI)
        {
            accountid = AI;
        }
        public void setBalance(double b)
        {
            balance = b;
        }
        public String getAccountName()
        {
            return accountName;
        }
        public String getAccountId()
        {
            return accountid;
        }
        public double getBalance()
        {
            return balance;
        }
        public void depositMoney(double amount)
        {
            if (amount > 0.0)
                balance = balance + amount;
        }
        public void withdrawMoney(double amount)
        {
            if (amount > 500.00)
                balance = balance - amount;
        }
        public void showDetails()
        {
            Console.WriteLine("Account name is: " +accountName);
            Console.WriteLine("Account id is: " +accountid);
            Console.WriteLine("Balance is: " +balance);
        }


        static void Main(string[] args)
        {
            Account A1 = new Account();
            A1.setAccountName("Student");
            A1.setAccountId("J000h1");
            A1.setBalance(60000.00);

            Console.WriteLine("Account name is" + A1.getAccountName());
            Console.WriteLine("Account id is" +A1.getAccountId());
            Console.WriteLine("Balance is" +A1.getBalance());

            A1.depositMoney(500.00);
            Console.WriteLine("After deposite money the balance is" + A1.getBalance());

            A1.withdrawMoney(1000.00);
            Console.WriteLine("After withdraw money the balance is " + A1.getBalance());

            Account A2 = new Account();
            A2.setAccountName("Student One");
            A2.setAccountId("F000h1");
            A2.setBalance(50000.00);
            A2.showDetails();
            A2.depositMoney(500.00);
            Console.WriteLine("After deposite money the balance is" + A2.getBalance());

            A2.withdrawMoney(1000.00);
            Console.WriteLine("After withdraw money the balance is " + A2.getBalance());
        }
    }
}
