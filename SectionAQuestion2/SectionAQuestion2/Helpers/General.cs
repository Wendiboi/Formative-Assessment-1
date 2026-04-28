using System;
using System.Collections.Generic;
using System.Text;

namespace SectionAQuestion2.Helpers
{
    internal class General
    {
        public double WithdrawFromAccount(double balance, double amountToWithdraw)
        {
            if (amountToWithdraw > balance)
            {
                Console.WriteLine("Insufficient funds.");
                return balance;
            }
            Console.WriteLine("Withdrawal successful!");
            return balance - amountToWithdraw;
        }
    }
}
