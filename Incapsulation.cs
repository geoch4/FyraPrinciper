using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyraPrinciper
{
    public class Incapsulation
    {
        public class User
        {
            // Publik egenskap – kan läsas utifrån
            public string Username { get; private set; }

            // Privat fält – kan INTE nås direkt utifrån
            private string _password;

            public User(string username)
            {
                Username = username;
            }

            // Kontrollerad sättare för lösenord
            public void SetPassword(string password)
            {
                // Enkel validering – i verkligheten hade vi gjort mer
                if (password.Length < 6)
                {
                    Console.WriteLine("Lösenordet måste vara minst 6 tecken.");
                    return;
                }

                _password = password;
                Console.WriteLine("Lösenordet har sparats.");
            }

            // Metod för att kontrollera lösenord utan att avslöja det
            public bool CheckPassword(string passwordToCheck)
            {
                return _password == passwordToCheck;
            }
        }

       
            public static void Run()
            {
             Console.WriteLine();
             Console.WriteLine(" Inkapsling ");

                User user = new User("mikael");

                // Vi kan inte göra: user._password = "hej";  (privat)
                // Vi använder istället metoden SetPassword
                user.SetPassword("123");       // För kort, misslyckas
                user.SetPassword("Strong1!");  // Godkänt

                bool correct = user.CheckPassword("Strong1!");
                bool wrong = user.CheckPassword("fel");

                Console.WriteLine($"Rätt lösenord? {correct}");
                Console.WriteLine($"Fel lösenord? {wrong}");
            }
        }
    }





