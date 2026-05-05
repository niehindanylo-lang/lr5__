using System;
using System.Text;

namespace LabWork4
{
    public class MyClass
    {
        public double field1;
        public double field2;

        public MyClass(double f1, double f2)
        {
            field1 = f1;
            field2 = f2;
        }

        public virtual string GetInfo()
        {
            return $"Поле 1: {field1}, Поле 2: {field2}";
        }

        public virtual double ProcessFields()
        {
            return Math.Sqrt(field1 * field2);
        }
    }

    public class ChildClass : MyClass
    {
        public double fieldZ;

        public ChildClass(double f1, double f2, double fz) : base(f1, f2)
        {
            fieldZ = fz;
        }

        public override string GetInfo()
        {
            return base.GetInfo() + $", Поле Z: {fieldZ}";
        }

        public new double ProcessFields()
        {
            double val = (field1 * field2) + fieldZ;
            if (val < 0)
            {
                Console.WriteLine("Помилка: вираз під коренем від'ємний!");
                return 0;
            }
            return Math.Sqrt(val);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            try
            {
                Console.WriteLine("--- Створення об'єкта класа-предка ---");
                Console.Write("Введіть Поле 1 (x): ");
                double f1_p = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введіть Поле 2 (y): ");
                double f2_p = Convert.ToDouble(Console.ReadLine());

                MyClass parentObj = new MyClass(f1_p, f2_p);
                Console.WriteLine(parentObj.GetInfo());
                Console.WriteLine($"Результат (предок): {parentObj.ProcessFields():F4}");

                Console.WriteLine("\n--- Створення об'єкта класа-нащадка ---");
                Console.Write("Введіть Поле 1 (x): ");
                double f1_c = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введіть Поле 2 (y): ");
                double f2_c = Convert.ToDouble(Console.ReadLine());
                Console.Write("Введіть додаткове Поле Z (z): ");
                double fz_c = Convert.ToDouble(Console.ReadLine());

                ChildClass childObj = new ChildClass(f1_c, f2_c, fz_c);
                Console.WriteLine(childObj.GetInfo());
                Console.WriteLine($"Результат sqrt(xy + z): {childObj.ProcessFields():F4}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }

            Console.WriteLine("\nНатисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}