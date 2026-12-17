interface IShape
{
    double GetArea();
}

class Cirkel : IShape
{
    private double mål;

    public double Mål
    {
        get { return mål; }
        set { mål = value; }
    }

    public Cirkel(double mål)
    {
        Mål = mål;
    }

    public double GetArea()
    {
        return Mål * Mål * Math.PI;
    }
}

class Rektangel : IShape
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

    public double GetArea()
    {
        return Mål1 * Mål2;
    }
}

class Trekant : IShape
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

    public Trekant(double målGL, double målH)
    {
        MålGL = målGL;
        MålH = målH;
    }

    public double GetArea()
    {
        return 0.5 * MålGL * MålH;
    }
}

class Program
{
    static void Main(string[] args)
    {
        List<IShape> shapes = new List<IShape>();
        shapes.Add(new Cirkel(5));
        shapes.Add(new Rektangel(5, 3));
        shapes.Add(new Trekant(5, 3));

        foreach (IShape shape in shapes)
        {
            Console.WriteLine(shape.GetArea());
        }
    }
}