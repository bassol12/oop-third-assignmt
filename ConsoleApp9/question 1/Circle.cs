using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9.question_1
{
    public class Circle :ICircle
    { 
        public int Radius { get; set; } 
        public double area
        
        {
            get { return Math.PI * Radius * Radius; }
        }
        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Circle: Radius = {Radius}, Area = {area}");
        }


    }
}
