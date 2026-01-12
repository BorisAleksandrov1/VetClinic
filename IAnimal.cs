public interface IAnimal
    {
        string Name { get; }
        DateTime Birthday { get; }
        string Breed { get; }
        string MedicalHistory { get; }
        double Weight { get; }
        string Color { get; }
        Status Status { get; set; }

        // Stickers instead of images
        string Sticker { get; }

        // Convenience
        string TypeName { get; }
    }