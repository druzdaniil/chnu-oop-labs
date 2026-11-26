using System.Collections.Generic;

namespace Lab12;

class Program
{
    static void Main(string[] args)
    {
        Program program = new Program();
        
        Console.WriteLine("#1.1:");
        Park park = new Park();
        park.AddTree(new Tree("Oak", 120, 25.5));
        park.AddTree(new Tree("Pine", 60, 30.0));
        park.AddTree(new Tree("Birch", 40, 18.2));
        park.AddTree(new Tree("Maple", 80, 22.7));
        Console.WriteLine($"Trees count: {park.Count}");
        park.Show();
        
        Console.WriteLine($"Find 'Pine': {park.FindByName("Pine")}");
        Console.WriteLine($"Find 'Cedar': {park.FindByName("Cedar")}\n");

        park.InsertTree(1, new Tree("Cedar", 200, 35.0));
        Console.WriteLine($"After Insert 'Cedar' at index 1,  count: {park.Count}:");
        park.Show();

        park.RemoveByName("Birch");
        Console.WriteLine($"After Remove 'Birch', count: {park.Count}");
        park.Show();

        Console.WriteLine("#1.2:");
        Console.WriteLine("Sorted by name:");
        park.SortByName();
        park.Show();

        Console.WriteLine("Sorted by age:");
        park.SortByAge();
        park.Show();

        Console.WriteLine("Sorted by height:");
        park.SortByHeight();
        park.Show();

        Console.WriteLine("#1.3:");
        Tree[] treesArray =
        {
            new Tree("Spruce", 90, 28.0),
            new Tree("Willow", 50, 15.5),
            new Tree("Linden", 70, 20.0)
        };
        List<Tree> treesList = new List<Tree>(treesArray);
        Console.WriteLine($"List created from array, count: {treesList.Count}");

        treesArray[0].Age = 999;
        Console.WriteLine($"Changed via array, list[0]: {treesList[0]}");

        treesList.Add(new Tree("Ash", 30, 12.0));
        Console.WriteLine($"After Add: list count = {treesList.Count}, array length = {treesArray.Length}");

        Tree[] newArray = treesList.ToArray();
        Console.WriteLine($"List converted to array, length: {newArray.Length}\n");
        
        Console.WriteLine("#1.4:");
        Repository<Tree> repository = new Repository<Tree>();
        repository.Add(new Tree("Poplar", 35, 27.0));
        repository.Add(new Tree("Cherry", 25, 8.5));
        Tree treeCreated = repository.CreateAndAdd();
        Console.WriteLine($"Created by new T(): {treeCreated}");
        repository.Sort();
        Console.WriteLine("Repository after sort:");
        repository.Show();
        Console.WriteLine($"Max in repository: {repository.FindMax()}\n");
        
        Console.WriteLine("#2:");
        HashSet<Train> trains = new HashSet<Train>();
        trains.Add(new Train("TRAIN-1", "Kyiv", 420));
        trains.Add(new Train("TRAIN-2", "Lviv", 380));
        trains.Add(new Train("TRAIN-3", "Odesa", 510));
        Console.WriteLine($"Count after 3 different trains: {trains.Count}\n");

        bool isAdded = trains.Add(new Train("TRAIN-1", "Kyiv", 420));
        Console.WriteLine($"Duplicate added: {isAdded}");
        Console.WriteLine($"Count after duplicate: {trains.Count}\n");

        Console.WriteLine($"Contains TRAIN-2 Lviv: {trains.Contains(new Train("TRAIN-2", "Lviv", 1))}\n");
        Console.WriteLine("HashSet content:");
        program.ShowTrains(trains);
    }

    void ShowTrains(HashSet<Train> trainSet)
    {
        foreach (Train train in trainSet)
        {
            Console.WriteLine(train);
        }
        Console.WriteLine();
    }
}

class Tree : IComparable<Tree>
{
    private string name;
    private int age;
    private double height;

    public string Name { get { return name; } }
    public int Age { get { return age; } set { age = value; } }
    public double Height { get { return height; } }

    public Tree()
    {
        name = "Unknown";
        age = 0;
        height = 0;
    }

    public Tree(string name, int age, double height)
    {
        this.name = name;
        this.age = age;
        this.height = height;
    }

    public int CompareTo(Tree? other)
    {
        if (other == null) return 1;
        return this.name.CompareTo(other.name);
    }

    public override string ToString()
    {
        return $"Tree: {name}, age: {age} years, height: {height} m";
    }
}

class CompareByAge : IComparer<Tree>
{
    public int Compare(Tree? x, Tree? y)
    {
        return x!.Age.CompareTo(y!.Age);
    }
}

class CompareByHeight : IComparer<Tree>
{
    public int Compare(Tree? x, Tree? y)
    {
        return x!.Height.CompareTo(y!.Height);
    }
}

class Park
{
    private List<Tree> trees = new List<Tree>();

    public int Count { get { return trees.Count; } }

    public void AddTree(Tree tree)
    {
        trees.Add(tree);
    }

    public void InsertTree(int index, Tree tree)
    {
        trees.Insert(index, tree);
    }

    public void RemoveByName(string name)
    {
        Tree? tree = FindByName(name);
        if (tree != null)
        {
            trees.Remove(tree);
        }
    }

    public Tree? FindByName(string name)
    {
        return trees.Find(t => t.Name == name);
    }

    public void SortByName()
    {
        trees.Sort();
    }

    public void SortByAge()
    {
        trees.Sort(new CompareByAge());
    }

    public void SortByHeight()
    {
        trees.Sort(new CompareByHeight());
    }

    public void Show()
    {
        foreach (Tree tree in trees)
        {
            Console.WriteLine(tree);
        }
        Console.WriteLine();
    }
}

class Repository<T> where T : class, IComparable<T>, new()
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T CreateAndAdd()
    {
        T item = new T();
        items.Add(item);
        return item;
    }

    public void Sort()
    {
        items.Sort();
    }

    public T FindMax()
    {
        T max = items[0];
        foreach (T item in items)
        {
            if (item.CompareTo(max) > 0)
            {
                max = item;
            }
        }
        return max;
    }

    public void Show()
    {
        foreach (T item in items)
        {
            Console.WriteLine(item);
        }
    }
}

class Train
{
    private string number;
    private string destination;
    private int passengers;

    public string Number { get { return number; } }
    public string Destination { get { return destination; } }
    public int Passengers { get { return passengers; } }

    public Train(string number, string destination, int passengers)
    {
        this.number = number;
        this.destination = destination;
        this.passengers = passengers;
    }

    public override bool Equals(object? obj)
    {
        if (obj is Train other)
        {
            return number == other.number && destination == other.destination;
        }
        return false;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(number, destination);
    }

    public override string ToString()
    {
        return $"Train: {number}, destination: {destination}, passengers: {passengers}";
    }
}