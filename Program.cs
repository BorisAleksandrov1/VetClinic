using System;
using System.Collections.Generic;
using System.Globalization;

namespace VetClinicConsole
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Seed pets (like the tutorial suggests testing with a couple of animals)
            var pets = new List<IAnimal>
            {
                new Cat("Milo", new DateTime(2022, 5, 10), "British Shorthair", "Vaccinated. No allergies.", 4.2, "Gray", "Feather wand"),
                new Dog("Rex", new DateTime(2021, 11, 2), "Labrador", "Hip check 2024 - OK.", 28.5, "Black")
            };

            while (true)
            {
                Console.Clear();
                PrintHeader();
                PrintPets(pets);

                Console.WriteLine();
                Console.WriteLine("Menu:");
                Console.WriteLine("1) Add new pet");
                Console.WriteLine("2) View pet details");
                Console.WriteLine("3) Adopt a pet");
                Console.WriteLine("0) Exit");
                Console.Write("> ");

                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        AddNewPet(pets);
                        break;
                    case "2":
                        ViewDetails(pets);
                        break;
                    case "3":
                        AdoptPet(pets);
                        break;
                    case "0":
                        return;
                    default:
                        Pause("Invalid choice.");
                        break;
                }
            }
        }

        static void PrintHeader()
        {
            Console.WriteLine("===================================");
            Console.WriteLine(" Vet Clinic (Console Edition) 🩺");
            Console.WriteLine(" Stickers mode: 🐱 🐶 ✅ 🟢");
            Console.WriteLine("===================================");
        }

        static void PrintPets(List<IAnimal> pets)
        {
            if (pets.Count == 0)
            {
                Console.WriteLine("No pets yet. Add one! 🐾");
                return;
            }

            for (int i = 0; i < pets.Count; i++)
            {
                var p = pets[i];
                string statusSticker = p.Status == Status.Adopted ? "✅" : "🟢";
                Console.WriteLine($"{i + 1}. {p.Sticker} {p.Name} ({p.TypeName}) {statusSticker}");
            }
        }

        static void AddNewPet(List<IAnimal> pets)
        {
            Console.Clear();
            PrintHeader();
            Console.WriteLine("Add New Pet ➕");
            Console.WriteLine();

            string type = ReadChoice("Type (1=Cat, 2=Dog): ", new[] { "1", "2" });

            string name = ReadMinLen("Name (min 3 chars): ", 3);
            string breed = ReadMinLen("Breed (min 5 chars): ", 5);
            string color = ReadMinLen("Color (min 3 chars): ", 3);
            string medicalHistory = ReadMinLen("Medical history (min 10 chars): ", 10);

            DateTime birthday = ReadDate("Birthday (yyyy-MM-dd): ");

            double weight = ReadDoubleMin("Weight (kg, min 0.5): ", 0.5);

            IAnimal newPet;
            if (type == "1")
            {
                string favToy = ReadMinLen("Favorite toy (min 3 chars): ", 3);
                newPet = new Cat(name, birthday, breed, medicalHistory, weight, color, favToy);
            }
            else
            {
                newPet = new Dog(name, birthday, breed, medicalHistory, weight, color);
            }

            pets.Add(newPet);
            Pause($"Added: {newPet.Sticker} {newPet.Name} ({newPet.TypeName}) 🐾");
        }

        static void ViewDetails(List<IAnimal> pets)
        {
            if (pets.Count == 0)
            {
                Pause("No pets to view.");
                return;
            }

            int index = ReadIndex(pets.Count, "Enter pet number to view: ") - 1;
            var p = pets[index];

            Console.Clear();
            PrintHeader();
            Console.WriteLine("Pet Details 📋");
            Console.WriteLine();

            Console.WriteLine($"Sticker: {p.Sticker}");
            Console.WriteLine($"Name: {p.Name}");
            Console.WriteLine($"Type: {p.TypeName}");
            Console.WriteLine($"Birthday: {p.Birthday:yyyy-MM-dd}");
            Console.WriteLine($"Breed: {p.Breed}");
            Console.WriteLine($"Color: {p.Color}");
            Console.WriteLine($"Weight: {p.Weight:F1} kg");
            Console.WriteLine($"Medical history: {p.MedicalHistory}");
            Console.WriteLine($"Status: {(p.Status == Status.Adopted ? "Adopted ✅" : "Not adopted 🟢")}");

            if (p is Cat c)
            {
                Console.WriteLine($"Favorite toy: {c.FavoriteToy} 🧸");
            }

            Pause();
        }

        static void AdoptPet(List<IAnimal> pets)
        {
            if (pets.Count == 0)
            {
                Pause("No pets to adopt.");
                return;
            }

            int index = ReadIndex(pets.Count, "Enter pet number to adopt: ") - 1;
            var p = pets[index];

            if (p.Status == Status.Adopted)
            {
                Pause($"{p.Name} is already adopted ✅");
                return;
            }

            p.Status = Status.Adopted;
            Pause($"{p.Name} has been adopted! 🎉✅");
        }

        // ---------- Input helpers ----------
        static string ReadChoice(string prompt, string[] allowed)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine()?.Trim();
                foreach (var a in allowed)
                {
                    if (input == a) return input!;
                }
                Console.WriteLine("Invalid choice. Try again.");
            }
        }

        static string ReadMinLen(string prompt, int minLen)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();
                if (value.Length >= minLen) return value;
                Console.WriteLine($"Too short. Minimum {minLen} characters.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();
                if (DateTime.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                    return dt;

                Console.WriteLine("Invalid date format. Example: 2024-09-30");
            }
        }

        static double ReadDoubleMin(string prompt, double min)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();

                if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var d) && d >= min)
                    return d;

                Console.WriteLine($"Invalid number. Must be >= {min}. Use dot for decimals (e.g. 3.5).");
            }
        }

        static int ReadIndex(int count, string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? "").Trim();

                if (int.TryParse(value, out int index) && index >= 1 && index <= count)
                    return index;

                Console.WriteLine($"Enter a number from 1 to {count}.");
            }
        }

        static void Pause(string? message = null)
        {
            if (!string.IsNullOrWhiteSpace(message))
                Console.WriteLine(message);

            Console.WriteLine();
            Console.WriteLine("Press ENTER to continue...");
            Console.ReadLine();
        }
    }
}
