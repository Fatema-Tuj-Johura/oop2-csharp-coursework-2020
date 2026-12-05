using System;

namespace ShapeApplication
{
    public abstract class Shape
    {
        private double area;
        private double perimeter;

        public Shape()
        {

        }
        public void setArea(double area)
        {
            this.area = area;
        }
        public double getArea()
        {
            return area;
        }
        public void setPerimeter(double perimeter)
        {
            this.perimeter = perimeter;
        }
        public double getPerimeter()
        {
            return perimeter;
        }
        public  abstract double calculateArea();
        public abstract double calculatePerimeter();
        public abstract void showDisplay();

    }
    class Circle : Shape
    {
        private double radius;
        public Circle() : base()
        {
        }
        public Circle(double radius)
        {
            this.radius = radius;
            base.setArea(calculateArea());
            base.setPerimeter(calculatePerimeter());
        }
        public void setRadius(double radius)
        {
            this.radius = radius;
        }
        public double getRadius()
        {
            return radius;
        }
        public override double calculatePerimeter()
        {
            double circlePerimeter = 2 * getRadius() * Math.PI;
            base.setPerimeter(circlePerimeter);
            return circlePerimeter;
        }
        public override double calculateArea()
        {
            double circleArea = Math.PI * Math.Pow(getRadius(), 2);
            base.setArea(circleArea);
            return circleArea;
        }
        public override void showDisplay()
        {
            Console.WriteLine("Circle's radius is: " + getRadius() + " cm.");
            Console.WriteLine("Circle's Perimeter is: " + getPerimeter() + " cm.");
            Console.WriteLine("Circle's Area is: " + getArea() + " sq. cms.");
        }
    }
    class Triangle : Shape
    {
        private double height;
        private double _base;
        public Triangle(double height, double _base) : base()
        {
            this.height = height;
            this._base = _base;
            base.setArea(calculateArea());
            base.setPerimeter(calculatePerimeter());
        }
        public void setHeight(double height)
        {
            this.height = height;
        }
        public double getHeight()
        {
            return height;
        }
        public double getBase()
        {
            return _base;
        }
        public void setBase(double basee)
        {
            this._base = _base;
        }
        public override double calculatePerimeter()
        {
            double perimeter = (2 * getHeight()) + getBase();
            base.setPerimeter(perimeter);
            return perimeter;
        }
        public override double calculateArea()
        {
            double area = 0;
            area = (getBase() * getHeight()) / 2;
            setArea(area);
            return area;
        }
        public override void showDisplay()
        {
            Console.WriteLine("Triangle's height: " + getHeight() + " cm.");
            Console.WriteLine("Triangle's base: " + getBase() + " cm.");
            Console.WriteLine("Triangle's Perimeter: " + getPerimeter() + " cm.");
            Console.WriteLine("Triangle's Area: " + getArea() + " sq. cm.");
        }

    }

    class Rectangle : Shape
    {
        private double breadth;
        private double length;
        public Rectangle(double breadth, double length) : base()
        {
            this.breadth = breadth;
            this.length = length;
            base.setArea(calculateArea());
            base.setPerimeter(calculatePerimeter());
        }
        public void setBreadth(double breadth)
        {
            this.breadth = breadth;
        }
        public double getBreadth()
        {
            return breadth;
        }
        public double getLength()
        {
            return length;
        }
        public void setLength(double length)
        {
            this.length = length;
        }
        public override double calculatePerimeter()
        {
            double perimeter = 2 * (getBreadth() + getLength());
            base.setPerimeter(perimeter);
            return perimeter;
        }
        public override double calculateArea()
        {
            double area = 0;
            area = (getLength() * getBreadth());
            setArea(area);
            return area;
        }
        public override void showDisplay()
        {
            Console.WriteLine("Rectangle's breadth: " + getBreadth() + " cm.");
            Console.WriteLine("Rectangle's length: " + getLength() + " cm.");
            Console.WriteLine("Rectangle's Perimeter: " + getPerimeter() + " cms.");
            Console.WriteLine("Rectangle's Area: " + getArea() + " sq. cm.");
        }

    }



    class Program
    {
        static void Main(string[] args)
        {
            Circle C1 = new Circle();
            Console.WriteLine("Enter circle's radius: ");
            double radius = Convert.ToDouble(Console.ReadLine());
            C1.setRadius(radius);
            C1.calculateArea();
            C1.calculatePerimeter();
            C1.showDisplay();
            Console.WriteLine("\n");

            Console.WriteLine("Enter triangle's base: ");
            double basee = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter triangle's height: ");
            double height = Convert.ToDouble(Console.ReadLine());
            Triangle triangle = new Triangle(height, basee);
            triangle.showDisplay();
            Console.WriteLine("\n");

            Console.WriteLine("Enter rectangle's breadth: ");
            double breadth = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Enter rectangle's length: ");
            double length = Convert.ToDouble(Console.ReadLine());
            Rectangle rectangle = new Rectangle(breadth, length);
            rectangle.showDisplay();


        }
    }
}
