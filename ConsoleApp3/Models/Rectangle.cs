
namespace ConsoleApp3.Models;

internal class Rectangle
{
    public double Width { get; set; }

    public double Height { get; set; }

    public double Area
    {
        get
        {
            return Width * Height;
        }
    }

    public double Perimeter
    {
        get
        {
            return 2 * (Width + Height);
        }
    }

    public void Print()
    {
        Console.WriteLine($"Width: {Width}, Height: {Height}, Area: {Area}, Perimeter: {Perimeter}");
    }
}
