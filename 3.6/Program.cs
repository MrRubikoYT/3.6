using System;
using System.Collections.Generic;
using System.Linq;

public class Turisticheskay_k
{
    public string Name { get; set; }
    public List<Klienti> KlientiList { get; set; }

    public Turisticheskay_k(string name)
    {
        Name = name;
        KlientiList = new List<Klienti>();
    }

    // Метод для добавления лекарства в аптеку
    public void AddKlienti(Klienti klienti)
    {
        KlientiList.Add(klienti);
    }

    // Метод для получения полной информации об аптеке
    public string GetInfo()
    {
        string klientiInfo = string.Join(", ", KlientiList.Select(l => l.GetInfo()));
        return $"Туристическая компания: {Name}, {klientiInfo}";
    }

    // Метод для выяснения стоимости самого дорогого лекарства
    public int MaxPrice()
    {
        return KlientiList.Max(l => l.Rasmer_Strah);
    }

    // Метод для нахождения общей стоимости всех лекарств
    public int TotalPrice()
    {
        return KlientiList.Sum(l => l.Rasmer_Strah);
    }
}

public class Klienti
{
    public string Familiya { get; set; }
    public int Rasmer_Strah { get; set; }

    public Klienti(string familiya, int rasmer_Strah)
    {
        Familiya = familiya;
        Rasmer_Strah = rasmer_Strah;
    }

    // Метод для получения информации о лекарстве
    public string GetInfo()
    {
        return $"\nФамилия: {Familiya}, Размер страховки: {Rasmer_Strah}";
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine($"Введите название туристической компании");
        var Turist1 = new Turisticheskay_k(Console.ReadLine());

        for (int i = 0; i < 4; i++)
        {
            string tur1 = "";
            int tur1_c = 0;
            Console.WriteLine("Введите фамилию туриста");
            tur1 = Convert.ToString(Console.ReadLine());
            Console.WriteLine($"Введите размер страховки {tur1}");
            tur1_c = Convert.ToInt32(Console.ReadLine());
            Turist1.AddKlienti(new Klienti(tur1, tur1_c));
        }


        Console.WriteLine(Turist1.GetInfo());
        Console.WriteLine($"Самая дорогая стоимость лекарства в аптеке {Turist1.Name}: {Turist1.MaxPrice()}");
        Console.WriteLine($"Общая стоимость всех лекарств в аптеке {Turist1.Name}: {Turist1.TotalPrice()}");
    }
}
