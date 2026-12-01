//funktioner og metoder
//======================================================================================================
double CalculateBmi(double height, double weight)
{
    return weight / Math.Pow(height, 2);
}

Console.WriteLine(CalculateBmi(height: 1.75, weight: 80)); //for at man kunne forstå koden bedre
Console.WriteLine(CalculateBmi(1.95, 100));
Console.WriteLine(CalculateBmi(1.5, 60));
//======================================================================================================

//======================================================================================================
//                                             😡😡😡😡😡😡😡

int  IntPlusInt(int intA, int intB)
{
    return intA + intB;
}

double IntPlusInt(int intA, double doubleA)
{
    return intA + doubleA;
}

double DoublePlusInt(double doubleA, int intA)
{
    return DoublePlusInt;
}
//======================================================================================================

double Plus(double doubleA, int intA)     //må have den samme metode navn men forskellige datatyper(f.eks int, double)
{
    return (double) (doubleA + intA);
}

Console.WriteLine(Plus(2.5, 3));



// double height = 1.75;
// double weight = 80;
// double bmi = weight / Math.Pow(height, 2);

// Console.WriteLine("BMI: " + bmi);

// double height1 = 1.95;
// double weight1 = 100;
// double bmi1 = weight1 / Math.Pow(height1, 2);

// Console.WriteLine("BMI: " + bmi1);

// double height2 = 2.5;
// double weight2 = 150;
// double bmi2 = weight2 / Math.Pow(height2, 2);

// Console.WriteLine("BMI: " + bmi2);

// double height3 = 0.45;
// double weight3 = 18;
// double bmi3 = weight3 / Math.Pow(height3, 2);

// Console.WriteLine("BMI: " + bmi3);