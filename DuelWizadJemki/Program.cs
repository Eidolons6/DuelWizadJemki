using System;

Wizard wizardA = new Wizard("Jeki", 20);
Wizard wizardB = new Wizard("Phainon", 1000);

Console.WriteLine("Permainan Dimulai...\n");
Console.WriteLine("Statistik Awal");
wizardA.ShowStats();
wizardB.ShowStats();

string pilihan;

while (true)
{
    Console.Clear();

    Console.WriteLine($"1. {wizardA.Name} menyerang {wizardB.Name}");
    Console.WriteLine($"2. {wizardB.Name} menyerang {wizardA.Name}");
    Console.WriteLine($"3. {wizardA.Name} melakukan heal");
    Console.WriteLine($"3. {wizardB.Name} melakukan heal");

    Console.WriteLine("\nPilihanmu (1/2/3/4): ");
    pilihan = Console.ReadLine();

    if (pilihan == "1") wizardA.Attack(wizardB);
    else if (pilihan == "2") wizardB.Attack(wizardA);
    else if (pilihan == "3") wizardA.Heal();
    else if (pilihan == "4") wizardB.Heal();
    else Console.WriteLine("Pilihanmu tidak valid");

    if (wizardA.Energy <= 0 || wizardB.Energy <= 0)
    {
        Console.WriteLine("Permainan berkahir");
        if (wizardA.Energy > wizardB.Energy)
        {
            Console.WriteLine($"{wizardB} berhasil di kalahkan");
            Console.WriteLine($"{wizardA.Name} Menang");
        }
        else
        {
            Console.WriteLine($"{wizardA} berhasil di kalahkan");
            Console.WriteLine($"{wizardB.Name} Menang");
        }

        break;
    }

    Console.ReadLine();
}

//wizardA.Attack(wizardB);
//wizardB.Attack(wizardA);
//wizardA.Attack(wizardB);
//wizardB.Heal(); 

wizardA.ShowStats();
wizardB.ShowStats();

Console.WriteLine("Kamu Menang yes! yes! yes!");

public class Wizard
{
    //Field
    public string Name;
    public int Energy;
    public int Damage;


    //Constructor
    public Wizard(string name, int damage)
    {
        Name = name;
        Energy = 100;
        Damage = damage;
    }

    //Deklarasi Method
    public void ShowStats()
    {
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Energy: {Energy}\n");
    }

    public void Attack(Wizard enemyObj)
    {
        enemyObj.Energy -= Damage;
        Console.WriteLine($"{Name} menyerang {enemyObj.Name}");
        Console.WriteLine($"Sisa energy {enemyObj.Name}: {enemyObj.Energy}\n");
    }

    public void Heal()
    {
        if (Energy >= 100)
        {
            Console.WriteLine("Gagal melakukan heal, Energy sudah men capai batas!");
        }
        else
        {
            if (Energy > 95)
            {
                Energy = 100;
            }
            else
            {
                Energy += 5;
            }
            Console.WriteLine($"{Name} Berhasil melakukan heal. Energi mengingkat menjadi {Energy}");
        }
    }
}