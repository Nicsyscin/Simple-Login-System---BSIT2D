using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Simple_Login_System___BSIT_2D
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string validUsername = "admin";
            string validPassword = "admin1234";
            int loginAttempts = 0;
            bool isAuthenticated = false;

            while (loginAttempts < 3 && !isAuthenticated)
            {
                Console.Write("Enter username: ");
                String username = Console.ReadLine();

                Console.Write("Enter password: ");
                String password = Console.ReadLine();

                if (username == validUsername && password == validPassword)
                {
                    isAuthenticated = true;
                    Console.WriteLine("Login Successful!");
                }
                else
                {
                    loginAttempts++;
                    int remainingAttempts = 3 - loginAttempts;
                    if (remainingAttempts > 0)
                    {
                        Console.WriteLine("Invalid username or password. You have " + remainingAttempts + " attempts remaining.");
                    }
                    else
                    {
                        Console.WriteLine("\nToo many failed login attempts,");
                    }
                }
                Console.WriteLine();

            }
            Console.ReadLine();
            }
        }


    }

