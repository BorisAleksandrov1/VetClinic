public class Cat : IAnimal
    {
        public string Name { get; }
        public DateTime Birthday { get; }
        public string Breed { get; }
        public string MedicalHistory { get; }
        public double Weight { get; }
        public string Color { get; }
        public string FavoriteToy { get; }
        public Status Status { get; set; }

        public string Sticker => "🐱";
        public string TypeName => "Cat";

        public Cat(string name, DateTime birthday, string breed, string medicalHistory, double weight, string color, string favoriteToy)
        {
            Name = name;
            Birthday = birthday;
            Breed = breed;
            MedicalHistory = medicalHistory;
            Weight = weight;
            Color = color;
            FavoriteToy = favoriteToy;
            Status = Status.NotAdopted;
        }
    }