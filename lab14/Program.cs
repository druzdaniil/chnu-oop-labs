namespace Lab14;
using System.Text.Json;
using System.Text.Json.Serialization;

class Program
{
    static void Main(string[] args)
    {
        Medicine originalMedicine = new Medicine("Aspirin", 10, 45.5) { recommendationsMedicine = "Take after meal" }; 
        Console.WriteLine($"Original object: {originalMedicine}");
        Console.WriteLine("---------------------------\n");
        
        string jsonDefault = JsonSerializer.Serialize(originalMedicine);
        Console.WriteLine($"json = {jsonDefault}");
        Console.WriteLine("---------------------------\n");
        
        JsonSerializerOptions options = new JsonSerializerOptions { IncludeFields = true };
        string jsonString = JsonSerializer.Serialize(originalMedicine, options);
        File.WriteAllText("medicine.json", jsonString);
        Console.WriteLine("End of serialization");
        Console.WriteLine($"Text in file: {jsonString}");
        Console.WriteLine("---------------------------\n");

        string jsonFromFile = File.ReadAllText("medicine.json");
        Medicine? newMedicine = JsonSerializer.Deserialize<Medicine>(jsonFromFile, options);
        Console.WriteLine($"New object: {newMedicine}");
    }
}

class Medicine : IJsonOnSerializing 
{
    private string medicineName;
    private int numberOfMedicine;
    private double priceOfMedicine;
    public string recommendationsMedicine = "";

    public string MedicineName
    {
        get { return medicineName; }
        set { medicineName = value; }
    }
    
    public int NumberOfMedicine
    {
        get { return numberOfMedicine; }
        set { numberOfMedicine = value; }
    }
    public double PriceOfMedicine
    {
        get { return priceOfMedicine; }
        set { priceOfMedicine = value; }
    }

    public Medicine() : this("UNDEFINED", 0, 0.0)
    {
    }

    public Medicine(string medicineName, int numberOfMedicine, double priceOfMedicine)
    {
        this.medicineName = medicineName;
        this.numberOfMedicine = numberOfMedicine;
        this.priceOfMedicine = priceOfMedicine;
    }

    public void OnSerializing()
    {
        Console.WriteLine("Serialization started");
    }

    public override string ToString()
    {
        return $"Medicine \"{medicineName}\", quantity: {numberOfMedicine}, price: {priceOfMedicine} UAH, recommendations: {recommendationsMedicine}";
    }
}