using System;
using System.Net.Http.Headers;

namespace AccountApplication
{
    class Account
    {
        private String accName;
        private String acid;
        private double balance;

        public Account()
        {
            Console.WriteLine("");
        }
        public Account(String ac,String id,double b )
        {
            Console.WriteLine("");
            accName = ac;
            acid = id;
            balance = b;

        }
        public void setAccountName(String ac)
        {
            accName = ac;
        }
        public void setAccountId(String id)
        {
            acid = id;
        }
        public void setBalance(double b)
        {
            balance = b;
        }
        public String getAccountName()
        {
            return accName;
        }
        public String getAccountId()
        {
            return acid;
        }
        public double getBalance()
        {
            return balance;
        }
        public void Deposit(double amount)
        {
            if (amount > 0.0)
                balance = balance + amount;
        }
        public void Withdraw(double amount)
        {
            if (amount > 500.00)
                balance = balance - amount;
        }
        public void Transfer(double amount, Account receiver)
        {
           
            if (amount<0.0)
        }

        static void Main(string[] args)
        {
            Account A1 = new Account();
            A1.setAccountName("Student One");
            A1.setAccountId("1001");
            A1.setBalance(50000);
            A1.Deposit(500.00);

            Console.WriteLine("Account name is " + A1.getAccountName());
            Console.WriteLine("Account id is " + A1.getAccountId());
            Console.WriteLine("Balance is " + A1.getBalance());

            A1.Deposit(500.00);
            Console.WriteLine("After deposite money the balance is" + A1.getBalance());

            A1.Withdraw(1000.00);
            Console.WriteLine("After withdraw money the balance is " + A1.getBalance());

        }
    }
}
