using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyraPrinciper
{
    public class Inheritance
    {
        // Skapar övergripande klass (parent) – gemensamma saker för alla fordon
        public class Vehicle
        {
            public string Brand { get; set; } // Offentlig egenskap

            public void Start()               // Metod som alla fordon kan använda
            {
                Console.WriteLine($"{Brand} startar motorn...");
            }
        }

        // Car ärver från Vehicle-detta är barn 1
        public class Car : Vehicle//Car ärver från Vehicle
        {
            public int NumberOfDoors { get; set; }

            public void Honk()
            {
                Console.WriteLine($"{Brand} med {NumberOfDoors} dörrar tutar: BEEP!");
            }
        }

        // Bike ärver också från Vehicle-detta är barn 2
        public class Bike : Vehicle //Bike ärver från Vehicle
        {
            public bool HasBell { get; set; }

            public void RingBell()
            {
                if (HasBell)
                {
                    Console.WriteLine($"{Brand} ringer i ringklockan: Ding ding!");
                }
                else
                {
                    Console.WriteLine($"{Brand} har ingen ringklocka.");
                }
            }
        }

        
        
            public static void Run()
            {
                Console.WriteLine();
                Console.WriteLine("Inheritance");

                Car car = new Car
                {
                    Brand = "Volvo",      // Egenskap från Vehicle
                    NumberOfDoors = 4
                };

                Bike bike = new Bike
                {
                    Brand = "Crescent",   // Egenskap från Vehicle
                    HasBell = true
                };

                car.Start();  // Metod från Vehicle
                car.Honk();   // Egen metod i Car

                bike.Start();    // Metod från Vehicle
                bike.RingBell(); // Egen metod i Bike
            }
        }
    }


