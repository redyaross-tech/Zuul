class Inventory
{
    // fields
    private int maxWeight;
    public Dictionary<string, Item> items;
    private readonly object statsLock = new object();

    // constructor
    public Inventory(int maxWeight)
    {
        this.maxWeight = maxWeight;
        this.items = new Dictionary<string, Item>();
    }
    // methods
    public bool Put(string itemName, Item item)
    {
        lock (statsLock){
            int weight = item.Weight;
            if (items.ContainsKey(itemName))
            {
                Console.WriteLine("This item is already in your backpack");
                return false;
            }
            if(weight <= FreeWeight())
            {
                items.Add(itemName, item);
                return true;
            }
            else
            {
                Console.WriteLine("There is no space in your backpack");
                return false;
            }
        }
    }
    public Item Get(string itemName)
    {
        if(items.TryGetValue(itemName, out Item item))
        {
            items.Remove(itemName);
            return item;
        }
        return null;
    }
    public int TotalWeight()
    {
        int total = 0;
        foreach(var x in items)
        {
            total += x.Value.Weight;
        }
        return total;
    }
    public int FreeWeight()
    {
        int freeweight = maxWeight - TotalWeight();
        return freeweight;
    }
    public void ShowInventory()
    {
        if(items.Count == 0)
        {
            Console.WriteLine("No items in this inventory");
        }
        else
        {
            foreach(var x in items)
            {
            Console.WriteLine(x.Key);
            }
        }
    }
}