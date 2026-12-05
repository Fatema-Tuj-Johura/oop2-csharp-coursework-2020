using System;

namespace TriangleApplication
{
    class Triangle
    {
        private int x;
        private int y;
        private int z;

        public void setX(int tx) { x = tx; }
        public int getX() { return x; }
        public void setY(int ty) { y = ty; }
        public int getY() { return y; }
        public void setZ(int tz) { z = tz; }
        public int getZ() { return z; }

        public void Showinfo()
        {
            if (getX() == getY() && getY() == getZ()) { Console.WriteLine("The Triange is equilateral"); }
            else if (getX() == getY() || getY() == getZ() || getX() == getZ()) { Console.WriteLine("The triange is isosceles"); }
            else { Console.WriteLine("The Triangle is scalene"); }
        }

            static void Main(string[] args)
            {
                Triangle T1 = new Triangle();

                Console.WriteLine("Value of X:");
                T1.setX(Convert.ToInt32(Console.ReadLine()));
                Console.WriteLine("Value of Y:");
                T1.setY(Convert.ToInt32(Console.ReadLine()));
                Console.WriteLine("Value of Z:");
                T1.setZ(Convert.ToInt32(Console.ReadLine()));
                T1.Showinfo();
                Console.ReadLine();
            }
        }
    }

