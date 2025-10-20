using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount bankAccount = new BankAccount("Катя - Криминал", 5000);
            bankAccount.Deposit();
            bankAccount.Withdraw();

        }
    }
}
