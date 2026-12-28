
// Abstrakt basisklasse for alle figurer. Hver figur skal kunne beregne sit eget areal.
abstract class Shape
{
    // Returnerer arealet af figuren. Skal implementeres i den konkrete figur.
    public abstract double GetArea();
}

// Cirkel: arealet beregnes ud fra radius (A = π * r²).
class Cirkel : Shape
{
    private double radius;
    public double Radius
    {
        get { return radius; }
        set { radius = value; }
    }

    // Opretter en cirkel med den angivne radius.
    public Cirkel(double radius)
    {
        Radius = radius;
    }

    // A = π * r * r
    public override double GetArea()
    {
        return Math.PI * Radius * Radius;
    }
}


// Rektangel: arealet er bredde * højde (A = a * b).
class Rektangel : Shape
{
    private double bredde;

    public double Bredde
    {
        get { return bredde; }
        set { bredde = value; }
    }


    private double højde;
    public double Højde
    {
        get { return højde; }
        set { højde = value; }
    }

    // Opretter et rektangel med bredde og højde.
    public Rektangel(double bredde, double højde)
    {
        Bredde = bredde;
        Højde = højde;
    }

    // A = bredde * højde
    public override double GetArea()
    {
        return Bredde * Højde;
    }
}

// Trekant: arealet beregnes ud fra grundlinje og højde (A = ½ * g * h).
class Trekant : Shape
{
    private double grundlinje;

    public double Grundlinje
    {
        get { return grundlinje; }
        set { grundlinje = value; }
    }


    private double højde;
    public double Højde
    {
        get { return højde; }
        set { højde = value; }
    }

    // Opretter en trekant med grundlinje og højde.
    public Trekant(double grundlinje, double højde)
    {
        Grundlinje = grundlinje;
        Højde = højde;
    }

    // A = 0.5 * grundlinje * højde
    public override double GetArea()
    {
        return 0.5 * Grundlinje * Højde;
    }
}

// Program: indeholder startpunktet for programmet (Main).
class Program
{
    static void Main()
    {
        // Liste med figurer. Takket være arv kan alle gemmes som Shape.
        List<Shape> shapes = new List<Shape>();
        shapes.Add(new Cirkel(5));
        shapes.Add(new Rektangel(5, 3));
        shapes.Add(new Trekant(5, 3));


        // Gennemgår alle figurer og udskriver arealet af hver enkelt.
        foreach (Shape shape in shapes)
        {
            Console.WriteLine(shape.GetArea());
        }
    }
}
