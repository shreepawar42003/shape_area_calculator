using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shape_area_calculator
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string answer;
            float result;

            Console.WriteLine("what shape would you like to find the area of ? please enter 'r for rectangle or 'c' for circle ");
            answer = Console.ReadLine();

            if (answer == "r")
            {
                Console.WriteLine(" Enter height :");
                float height = float.Parse(Console.ReadLine());

                Console.WriteLine("Enter width :");
                float width = float.Parse(Console.ReadLine()));

                result = height * width;
                Console.WriteLine($"The area of the rectangle is: {result}" + );
            }
            else if (answer == "c")
            {
                Console.WriteLine("Enter radius of circel");
                float radius = float.Parse(Console.ReadLine());

                result = (float)(Math.PI * (radius * radius));

                Console.WriteLine($"The area of the circle is : {result}" );

            }
            else
            {:
                Console.WriteLine("Envalid key please read upper instruction clearly to perfect output :  ");
            }
        }
    }
}
