using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FyraPrinciper
{
    public class Shape //skapar en public basklass
    {
        public virtual void Draw()   // virtual → kan ersättas i barnklasser
        {
            Console.WriteLine("Ritar en generell form.");  // Standard-beteende
        }
    }
        

        //  SUBKLASS 1

        public class Circle : Shape   // Circle ärver från Shape
        {
            public override void Draw()  // override → ersätter Polymorfism.Draw()
            {
                Console.WriteLine("Ritar en cirkel.");  // Cirkels unika beteende
            }
        }

        // SUBKLASS 2 

        public class Square : Shape    // Square ärver också från Shape
        {
            public override void Draw()  // override → ersätter Shape.Draw()
            {
                Console.WriteLine("Ritar en fyrkant.");  // Fyrkantens beteende
            }
        }

        //KÖR-EXEMPEL 

        public static class PolymorphismExample
        {
            public static void Run()                         // Publik metod som kör exempel
            {
                Console.WriteLine();
                Console.WriteLine(" Polymorfism ");    // Rubrik i konsolen

                // Skapar en lista av typen Shape, men objekten är av olika typer
                List<Shape> shapes = new List<Shape>
            {
                new Shape(),     // Basklassen
                new Circle(),    // Subklass 1
                new Square()     // Subklass 2
            };

                // Loopar igenom listan
                foreach (var shape in shapes)//shape-lokal variabel
                {
                    shape.Draw();    // Dynamisk polymorfism → rätt metod körs
                    
                }
            }
        }
    }


