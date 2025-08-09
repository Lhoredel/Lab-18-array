using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_18_array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] passwords = new string[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter password {i + 1}: ");
                passwords[i] = Console.ReadLine();

                bool hasUpper = false, hasDigit = false, hasSpecial = false;

                if (passwords[i].Length >= 8)
                {
                    foreach (char c in passwords[i])
                    {
                        if (char.IsUpper(c)) hasUpper = true;
                        else if (char.IsDigit(c)) hasDigit = true;
                        else if (!char.IsLetterOrDigit(c)) hasSpecial = true;
                    }

                    if (hasUpper && hasDigit && hasSpecial)
                        Console.WriteLine("Password Strength: Strong\n");
                    else
                        Console.WriteLine("Password Strength: Weak\n");
                }
                else
                {
                    Console.WriteLine("Password Strength: Invalid (too short)\n");
                }
            }
        }
    }
}
    

