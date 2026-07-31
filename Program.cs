while (true)
{
    Console.WriteLine("=== GENERATOR HASEŁ ===");
    Console.WriteLine("1 - Generuj hasło");
    Console.WriteLine("2 - Wyjscie");
    string wybor = Console.ReadLine() ?? "";

    if (wybor == "1")
    {
        // --- pytanie o długość hasła ---
        Console.WriteLine("Podaj długość hasła (8-32):");
        string dlugoscTekst = Console.ReadLine() ?? "";
        int dlugosc;
        while (!int.TryParse(dlugoscTekst, out dlugosc) || dlugosc < 8 || dlugosc > 32)
        {
            Console.WriteLine("❌ Niepoprawna długość! Podaj liczbę od 8 do 32:");
            dlugoscTekst = Console.ReadLine() ?? "";
        }
        Console.WriteLine("Czy hasło ma zawierać cyfry? (t/n):");
        string czyCyfry = Console.ReadLine() ?? "";

        while (czyCyfry != "t" && czyCyfry != "n")
            {
            Console.WriteLine("❌ Wpisz 't' lub 'n':");
            czyCyfry = Console.ReadLine() ?? "";
            }

        Console.WriteLine("Czy hasło ma zawierać znaki specjalne? (t/n):");
        string czyZnakiSpecjalne = Console.ReadLine() ?? "";

        while (czyZnakiSpecjalne != "t" && czyZnakiSpecjalne != "n")
        {
            Console.WriteLine("❌ Wpisz 't' lub 'n':");
            czyZnakiSpecjalne = Console.ReadLine() ?? "";
        }

        string pula = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ";

        if (czyCyfry == "t")
            pula += "0123456789";
        if (czyZnakiSpecjalne == "t")
            pula += "!@#$%^&*()-_=+[]{}|;:,.<>?";
        Random rng = new Random();
        string haslo = "";
        for (int i = 0; i < dlugosc; i++)
        {
            int losowyIndeks = rng.Next(pula.Length);
            haslo += pula[losowyIndeks];
        }
        Console.WriteLine($"🔑 Wygenerowane hasło: {haslo}");


    }
    else if (wybor == "2")
        break;
    else
    {
        Console.WriteLine("❌ Nie ma takiej opcji!");
        continue;
    }
   

}
