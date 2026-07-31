using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PrintStuffNuGet;

namespace OperatorOverload
{
    class Program
    {
        // Ocverloading finder sted i de 2 metoder/funktioner herunder.
        // Overload metode/funktion 1
        public static int AddNumbers(int Number1, int Number2)
        {
            return (Number1 + Number2 + 2);
        }

        // Overload metode/funktion 2
        public static double AddNumbers(double Number1, double Number2)
        {
            return (Number1 + Number2 + 1);
        }

        public static T AddStuff<T>(T Value1, T Value2)
        {
            dynamic a = Value1;
            dynamic b = Value2;
            return (T)(a + b);
        }

        public static void UseGenericClassAsParameter<T>(TestGenericClass<T> This_Object)
        {
            This_Object.PrintValue();
            Console.WriteLine(This_Object);
        }

        public static void UseGenericClassAsParameterFixedType(TestGenericClass<int> This_Object)
        {
            This_Object.PrintValue();
            Console.WriteLine(This_Object);
        }
        public static void UseGenericClassParameterAsParameter<T>(T Value)
        {
            Console.WriteLine(Value);
        }

        static void Main(string[] args)
        {
            double Number1Double = 4.2;
            double Number2Double = 8.4;

            int Number1Int = 9;
            int Number2Int = 14;

            Point Point_Object_1 = new Point(1, 2);
            Point Point_Object_2 = new Point(3, 4);
            Point Point_Object_3 = new Point();
            Point Point_Object_4 = new Point();

            Console.WriteLine(Number1Int + " + " + Number2Int + " = " + AddNumbers(Number1Int, Number2Int) + " => AddNumbers");

            Console.WriteLine(Number1Double + " + " + Number2Double + " = " + AddNumbers(Number1Double, Number2Double) + " => AddNumbers");

            Console.WriteLine(Number1Int + " + " + Number2Int + " = " + AddStuff(Number1Int, Number2Int) + " => AddStuff");

            Console.WriteLine(Number1Double + " + " + Number2Double + " = " + AddStuff(Number1Double, Number2Double) + " => AddStuff");

            Console.WriteLine(Number1Int + " + " + Number2Double + " = " + AddStuff(Number1Int, Number2Double) + " => AddStuff");

            Console.WriteLine(Number1Int + " + " + Number2Double + " = " + AddStuff<double>(Number1Int, Number2Double) + " => AddStuff");

            Console.WriteLine(Number1Int + " + " + Number2Double + " = " + AddStuff<int>(Number1Int, (int)Number2Double) + " => Addstuff => Behandlet som 2 Integers !!!");

            Console.WriteLine("Lars + Pedersen = " + AddStuff<string>("Lars ", "Pedersen"));

            Point_Object_3 = Point_Object_1 + Point_Object_2;
            Console.WriteLine(Point_Object_1 + " + " + Point_Object_2 + " er : " + Point_Object_3);

            Point_Object_4 = AddStuff<Point>((Point)Point_Object_1, Point_Object_2);
            Console.WriteLine(Point_Object_1 + " + " + Point_Object_2 + " er : " + Point_Object_4);

            if (Point_Object_1 == Point_Object_2)
            {
                Console.WriteLine(Point_Object_1 + " er lig med " + Point_Object_2);
            }
            else
            {
                Console.WriteLine(Point_Object_1 + " er ikke lig med " + Point_Object_2);
            }

            if (Point_Object_1 != Point_Object_2)
            {
                Console.WriteLine(Point_Object_1 + " er ikke lig med " + Point_Object_2);
            }
            else
            {
                Console.WriteLine(Point_Object_1 + " er lig med " + Point_Object_2);
            }

            List<Point> PointList = new List<Point>();

            PointList.Add(new Point(3, 2));
            PointList.Add(new Point(3, 2));
            PointList.Add(new Point(2, 3));

            Console.WriteLine("");
            Console.WriteLine("Udskrift af alle punkter i Punkt listen");
            
            for (int PointCounter = 0; PointCounter < PointList.Count; PointCounter++)
            {
                Console.WriteLine($"Punkt {PointCounter + 1} har koordinaterne {PointList[PointCounter].ToExtendedString()}");
            }

            PointList = PointList.Distinct().ToList();

            Console.WriteLine("");
            Console.WriteLine("Udskrift af forskellige punkter i Punkt listen");
            
            for (int PointCounter = 0; PointCounter < PointList.Count; PointCounter++)
            {
                Console.WriteLine($"Punkt {PointCounter + 1} har koordinaterne {PointList[PointCounter].ToExtendedString()}");
            }
            Console.WriteLine();

            TestGenericClass<int> TestGenericClass_Int_Object = new TestGenericClass<int>(Value : 10);
            TestGenericClass_Int_Object.PrintValue();
            Console.WriteLine(TestGenericClass_Int_Object);
            Console.WriteLine();

            TestGenericClass<double> TestGenericClass_Double_Object = new TestGenericClass<double>(5.25);
            TestGenericClass_Double_Object.PrintValue();
            Console.WriteLine(TestGenericClass_Double_Object);
            Console.WriteLine();

            Console.WriteLine("Brug af UseGenericClassAs'xx' Funktioner");
            UseGenericClassAsParameter<int>(TestGenericClass_Int_Object);
            UseGenericClassAsParameterFixedType(TestGenericClass_Int_Object);
            UseGenericClassParameterAsParameter<int>(TestGenericClass_Int_Object.ClassValue);

            Console.WriteLine();

            Point Point_Object_5 = new Point();
            Point_Object_5 = AddStuff<Point>(Point_Object_1, Point_Object_2);
            Console.WriteLine(Point_Object_1 + " + " + Point_Object_2 + " er : " + Point_Object_5 + " => AddStuff");

            Console.WriteLine("");

            TestGenericClass<Point> TestGenericClass_Point_Object = new TestGenericClass<Point>(Point_Object_1);
            TestGenericClass_Point_Object.PrintValue();
            Console.WriteLine(TestGenericClass_Point_Object);

            Console.WriteLine();
            TestGenericClass_Point_Object.PrintStuff();

            Console.WriteLine();
            Point_Object_5.PrintStuff();

            Console.WriteLine();
            TestGenericClass_Int_Object.PrintStuff();

            Console.ReadLine();
        }
    }

}
