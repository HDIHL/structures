using System;

//1

public struct VectorV
{
    public double X;
    public double Y;
    public double Z;

    public VectorV(double x, double y, double z)   //конструктор
    {
        X = x;
        Y = y;
        Z = z;
    }

    public static VectorV operator *(VectorV v, double number)    //метод умножения вектора на число
    {
        return new VectorV(v.X * number, v.Y * number, v.Z * number);
    }


    public static VectorV operator +(VectorV v1, VectorV v2)   //метод сложения двух векторов
    {
        return new VectorV(v1.X + v2.X, v1.Y + v2.Y, v1.Z + v2.Z);
    }


    public static VectorV operator -(VectorV v1, VectorV v2)   //метод вычитания двух векторов
    {
        return new VectorV(v1.X - v2.X, v1.Y - v2.Y, v1.Z - v2.Z);
    }


    public void Print()
    {
        Console.WriteLine($"({X}, {Y}, {Z})");
    }
}


//2

public struct DecimalNum
{
    public int Number;             //поле для хранения числа

    public DecimalNum(int number)   //конструктор
    {
        Number = number;
    }

    public string ToBinary()       //метод для перевода числа в двоичную систему
    {
        return Convert.ToString(Number, 2);
    }

    public string ToOctal()         //метод для перевода числа в восьмеричную систему
    {
        return Convert.ToString(Number, 8);
    }

    public string ToHex()          //метод для перевода числа в шестнадцатеричную систему
    {
        return Convert.ToString(Number, 16);
    }
}


//3

public struct RGBColor
{
    public int R;  //поля
    public int G;
    public int B;

    public RGBColor(int r, int g, int b)  //конструктор
    {
        R = r;
        G = g;
        B = b;
    }

    public string ToHex()     //метод для перевода в HEX формат
    {
        return $"#{R:X2}{G:X2}{B:X2}";
    }

    public string ToHSL()     //метод для перевода в HSL
    {
        double r = R / 255.0;
        double g = G / 255.0;
        double b = B / 255.0;

        double max = Math.Max(r, Math.Max(g, b));
        double min = Math.Min(r, Math.Min(g, b));
        double h = 0, s = 0, l = (max + min) / 2;

        if (max != min)
        {
            double delta = max - min;
            s = l > 0.5 ? delta / (2 - max - min) : delta / (max + min);

            if (max == r)
                h = (g - b) / delta + (g < b ? 6 : 0);
            else if (max == g)
                h = (b - r) / delta + 2;
            else
                h = (r - g) / delta + 4;

            h /= 6;
        }

        return $"H: {Math.Round(h * 360)}, S: {Math.Round(s * 100)}%, L: {Math.Round(l * 100)}%";     //возвращение HSL как строку в градусах и процентах
    }
    public string ToCMYK()   //метод для перевода в CMYK
    {
        double r = R / 255.0;
        double g = G / 255.0;
        double b = B / 255.0;

        double k = 1 - Math.Max(r, Math.Max(g, b));
        double c = (1 - r - k) / (1 - k + 0.00001);      //не делить на 0
        double m = (1 - g - k) / (1 - k + 0.00001);
        double y = (1 - b - k) / (1 - k + 0.00001);

        return $"C: {Math.Round(c * 100)}%, M: {Math.Round(m * 100)}%, Y: {Math.Round(y * 100)}%, K: {Math.Round(k * 100)}%";
    }
}

public class Program
{
    public static void Main()
    {
        //1

        VectorV v1 = new VectorV(1, 2, 3);
        VectorV v2 = new VectorV(4, 5, 6);

        VectorV sum = v1 + v2;
        Console.Write("sum: ");
        sum.Print();

        VectorV diff = v1 - v2;
        Console.Write("difference: ");
        diff.Print();

        VectorV mul = v1 * 2;
        Console.Write("v1 * 2: ");
        mul.Print();

        Console.ReadLine();
        //2

        DecimalNum num = new DecimalNum(42);

        Console.WriteLine("decimal: " + num.Number);
        Console.WriteLine("binary: " + num.ToBinary());
        Console.WriteLine("octal: " + num.ToOctal());
        Console.WriteLine("hex: " + num.ToHex());

        Console.ReadLine();
        //3

        RGBColor color = new RGBColor(255, 165, 0); //оранжевый

        Console.WriteLine("RGB: (" + color.R + ", " + color.G + ", " + color.B + ")");
        Console.WriteLine("HEX: " + color.ToHex());
        Console.WriteLine("HSL: " + color.ToHSL());
        Console.WriteLine("CMYK: " + color.ToCMYK());
    }
  
}