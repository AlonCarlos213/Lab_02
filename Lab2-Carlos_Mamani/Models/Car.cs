namespace Lab2_Carlos_Mamani.Models;

public class Car
{
    public int Id { get; set; }
    public string Plate { get; set; } = "";
    public string TransitSite { get; set; } = "";   // former: SedeTransito
    public string Color { get; set; } = "";

    // simple owner link
    public string OwnerType { get; set; } = "";     // "Person" | "Company"
    public int OwnerId { get; set; }
}