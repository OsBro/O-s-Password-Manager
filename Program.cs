using System;
using System.ComponentModel.Design;
namespace OsPasswordManager
{
    class Program
    {
        static List<PasswordEntry> passwordEntries = new List<PasswordEntry>();

        static void Main(string[] args)
        {   
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////// menu     
            Console.WriteLine("Welcome to O's Password Manager!");
            menu:
            Console.WriteLine("Menu:");
            Console.WriteLine("  1. Add Password");
            Console.WriteLine("  2. View Passwords");
            Console.WriteLine("  3. delete password");
            Console.WriteLine("  4. Exit");
        options:
            Console.WriteLine("Select an option: ");

            string StringInput = Console.ReadLine();
            if (!int.TryParse(StringInput, out int input))
            {
                Console.WriteLine("Invalid input. Please enter a number corresponding to the options.");
                goto options;
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////// option 1

            if (input == 1)
            {
                Console.WriteLine("\nEnter Service Name:");
                string service = Console.ReadLine();
                Console.WriteLine("Enter Username:");
                string username = Console.ReadLine();
                Console.WriteLine("Enter Password:");
                string password = Console.ReadLine();


                PasswordEntry entry = new PasswordEntry(service, username, password);
                Console.WriteLine("\nPassword added successfully! :)\n");
                passwordEntries.Add(entry);
                goto menu;

            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////// option 2

            else if (input == 2)
            {
                if (passwordEntries.Count == 0)
                {
                    Console.WriteLine("\n\nNo passwords stored yet.\n");
                }
                else
                {   Console.WriteLine("\n\nStored Passwords:");
                    foreach (var entry in passwordEntries)
                    {
                        Console.WriteLine($"Service: {entry.ServiceName}, Username: {entry.Username}, Password: {entry.Password} \n");
                    }
                    Console.WriteLine("\n");
                }
                goto menu;
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////// option 3

            else if (input == 3)
            {
                Console.WriteLine("\nEnter Entery Number to delete:");
                int entryNumber = Convert.ToInt32(Console.ReadLine());
                if (entryNumber < 1 || entryNumber > passwordEntries.Count)
                {
                    Console.WriteLine("\nInvalid entry number.\n");
                }
                else
                {
                    passwordEntries.RemoveAt(entryNumber - 1);
                    Console.WriteLine("\nEntry removed!\n\n");
                }
                goto menu;
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////// option 4

            else if (input == 4)
            {
                Console.WriteLine("\n\nGoodbye! see you later.\n");
                Environment.Exit(0);
            }

            ////////////////////////////////////////////////////////////////////////////////////////////////////////////// nethier

            else if (input > 4 || input < 1)
            {
                Console.WriteLine("\nInvalid option number selected. Please try again.\n");
                goto options;
            }
            ////////////////////////////////////////////////////////////////////////////////////////////////////////////// Main End

        }
    }
    class PasswordEntry
    {
        public string ServiceName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public PasswordEntry(string serviceName, string username, string password)
        {
            ServiceName = serviceName;
            Username = username;
            Password = password;
        }


        public override bool Equals(object? obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string ToString()
        {
            return $"Service: {ServiceName}, Username: {Username}, Password: {Password}";
        }

    }
}