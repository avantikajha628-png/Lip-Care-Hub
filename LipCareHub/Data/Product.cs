namespace LipCareHub.Data;

// Represents a single lip balm product in the catalogue.
public class Product
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Color { get; set; } = "#8C2F42";     // used to draw the balm icon on the frontend
    public string[] Ingredients { get; set; } = Array.Empty<string>();
    public string[] Benefits { get; set; } = Array.Empty<string>();
    public decimal Price { get; set; }

    // Attributes used for matching against quiz answers
    public string LipType { get; set; } = string.Empty;   // dry | chapped | normal | pigmented
    public bool Spf { get; set; }
    public bool Tint { get; set; }
    public string Flavor { get; set; } = string.Empty;    // vanilla | mint | strawberry | chocolate | coconut | unflavored
}

// The shape of the answers the quiz sends to the API.
public class QuizAnswers
{
    public string LipType { get; set; } = string.Empty;
    public bool NeedSpf { get; set; }
    public bool WantTint { get; set; }
    public string Flavor { get; set; } = string.Empty;
}
