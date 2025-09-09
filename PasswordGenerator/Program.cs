using System.Xml.Serialization;
using System.IO;

namespace PasswordGenerator
{
    public class Program
    {
        public const string characterList = "qwertyuiopasdfghjklzxcvbnm1234567890QWERTYUIOPASDFGHJKLZXCVBNM!@#$%^&*?";     

        public static void Main(string[] args)
        {
            //Generates Password
            Console.WriteLine("Hi! Let me generate a password for you");
            Console.WriteLine();
            bool program = true;

            while (program == true)
            {
                Console.WriteLine("Generating Password.....!");
                Console.WriteLine();
                string password = GeneratePassword(8);
                Console.WriteLine(password);

                //Prompt to ask which site or application is the password for
                Console.Write("What site/application are you generating the password for? ");
                string siteApp = Console.ReadLine();
                //Prints out the password
                Console.WriteLine("The password for " + siteApp + " is " + password + " and it is stored in password.text.");

                //Writes password and site in text file
                CreateTextFile(password, siteApp);
                Console.WriteLine();

                //Prompt to ask for more password generation
                Console.WriteLine("Do you have another site for me to generate a password for? (y/n)");
                string response = Console.ReadLine();

                if (response == "n")
                    break;
            }
            Console.WriteLine("Have a nice day!");
        }

        public static string GeneratePassword(int size)
        {
            Random random = new Random();

            char[] chars = new char[size];
            for (int i = 0; i < size; i++)
            {
                chars[i] = characterList[random.Next(characterList.Length)];
            }
            return new string(chars);
        }

        public static string CreateTextFile(string password, string website)
        {
            string filepath = "c:\\Users\\Example\\passwords.txt"; // Add directory and file name to where you would like to save your passwords

            //using (StreamWriter sw = File.CreateText(filepath))
            //{
            //    sw.WriteLine("Site: " + website + " | Password: " + password);
            //}

            using (StreamWriter sw = new StreamWriter(filepath, true))
            {
                sw.WriteLine("Site: " + website + " | Password: " + password);
            }

            return filepath;
        }


    }
}
