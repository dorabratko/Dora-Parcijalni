using Ispit.Model;

namespace Ispit.Konzola;

internal class Program
{
    static void Main(string[] args)
    {
        Ucenik[] ucenici = new Ucenik[3];

        for (int i = 0; i < 3; i++)
        {
            Ucenik u = new Ucenik();

            Console.WriteLine($"Unos za učenika {i + 1}");

            Console.Write("Ime: ");
            u.Ime = Console.ReadLine();

            Console.Write("Prezime: ");
            u.Prezime = Console.ReadLine();

            Console.Write("Datum rođenja (yyyy-mm-dd): ");
            u.DatumRodjenja = DateTime.Parse(Console.ReadLine());

            Console.Write("Prosjek: ");
            u.Prosjek = double.Parse(Console.ReadLine());

            ucenici[i] = u;

            Console.WriteLine();
        }

        Console.WriteLine("----- ISPIS UČENIKA -----");

        for (int i = 0; i < 3; i++)
        {
            Console.WriteLine($"Ime: {ucenici[i].Ime}");
            Console.WriteLine($"Prezime: {ucenici[i].Prezime}");
            Console.WriteLine($"Starost: {ucenici[i].Starost()} godina");
            Console.WriteLine($"Prosjek: {ucenici[i].Prosjek}");
            Console.WriteLine($"Opis uspjeha: {ucenici[i].IspisProsjeka()}");
            Console.WriteLine();
        }
    }
}
