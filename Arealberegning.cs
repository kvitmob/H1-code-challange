
abstract class Shape
{
    public abstract double GetArea();
}

class Cirkel : Shape
{
    private double mål; //radius
    public double Mål
    {
        get { return mål; }
        set { mål = value; }
    }

    public Cirkel(double mål)
    {
        Mål = mål;   
    }

    public override double GetArea()
    {
        return Math.PI * Mål * Mål;
    }
}


class Rektangel : Shape
{
    private double mål1;
   
    public double Mål1
    {
        get { return mål1; }
        set { mål1 = value; }
    }


    private double mål2;
    public double Mål2
    {
        get { return mål2; }
        set { mål2 = value; }
    }

    public Rektangel(double mål1, double mål2)
    {
        Mål1 = mål1;
        Mål2 = mål2;   
    }

    public override double GetArea()
    {
        return Mål1 * Mål2;
    }
}

class Trekant : Shape
{
    private double målGL;
   
    public double MålGL
    {
        get { return målGL; }
        set { målGL = value; }
    }


    private double målH;
    public double MålH
    {
        get { return målH; }
        set { målH = value; }
    }

    public Trekant(double målGL, double målH) // grundlinje og højde
    {
        MålGL = målGL;
        MålH = målH;   
    }

    public override double GetArea()
    {
        return 0.5 * MålGL * MålH;
    }
}

class Program 
{
    static void Main()
    {
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Cirkel(5));
        shapes.Add(new Rektangel(5, 3));
        shapes.Add(new Trekant(5, 3));
        
         
        foreach (Shape shape in shapes) 
        {
            Console.WriteLine(shape.GetArea());
        }
    }
}