using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9.question_1
{
    internal class Recctangle : IRectangle
    {
        public double length { get; set; }
        public double width { get; set; }
        public double area
        {
            get { return length * width; }
        }

        public void DisplayShapeInfo()
        {
            Console.WriteLine($"Rectangle: Length = {length}, Width = {width}, Area = {area}");


        }
    }
}