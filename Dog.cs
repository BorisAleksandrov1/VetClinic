public class Dog : IAnimal
    {
        public string Name { get; }
        public DateTime Birthday { get; }
        public string Breed { get; }
        public string MedicalHistory { get; }
        public double Weight { get; }
        public string Color { get; }
        public Status Status { get; set; }

        public string Sticker => "🐶";
        public string TypeName => "Dog";

        public Dog(string name, DateTime birthday, string breed, string medicalHistory, double weight, string color)
        {
            Name = name;
            Birthday = birthday;
            Breed = breed;
            MedicalHistory = medicalHistory;
            Weight = weight;
            Color = color;
            Status = Status.NotAdopted;
        }
    }
