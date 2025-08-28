namespace Lab2_Carlos_Mamani.Models.DTOs;

public class CreateCarDto
{
    public string Plate { get; set; } = "";
    public string TransitSite { get; set; } = "";
    public string Color { get; set; } = "";
    public string OwnerType { get; set; } = ""; // Person | Company
    public int OwnerId { get; set; }
}

public class UpdateCarDto : CreateCarDto { }