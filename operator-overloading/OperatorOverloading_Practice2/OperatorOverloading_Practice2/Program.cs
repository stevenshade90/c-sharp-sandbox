Box box1 = new Box(3, 4);
Box box2 = new Box(50, 25);
Box box3 = box1 + box2;
Console.WriteLine(box3.height);
Console.WriteLine(box3.width);


Length length1 = new Length(10);
Length length2 = new Length(5);
Length length3 = length1 * length2;
Console.WriteLine(length3.length);


Names name1 = new Names("Steve", "Shade");
Names name2 = new Names("Tim", "Shade");
Names name3 = name1 + name2;
Console.WriteLine(name3.First_Name);
Console.WriteLine(name3.Last_Name);

class Names
{
    public string First_Name { get; set; }
    public string Last_Name { get; set; }

    public Names (string a, string b)
    {
        First_Name = a;
        Last_Name = b;
    }

    public static Names operator+(Names name1, Names name2)
    {
        string first_combined = ($"{name1.First_Name}-{name2.First_Name}");
        string last_combined = $"{name1.Last_Name}-{name2.Last_Name}";
        Names combined_name = new Names(first_combined, last_combined);
        return combined_name;
    }
}

class Box
{
    public int width { get; set; }
    public int height { get; set; }

    public Box(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    public static Box operator +(Box box1, Box box2)
    {
        int h = box1.height + box2.height;
        int w = box1.width + box2.width;
        Box result = new Box(h, w);
        return result;
    }
}

class Length
{
    public int length { get; set; }

    public Length(int length)
    {
        this.length = length;
    }

    public static Length operator *(Length length1, Length length2)
    {
        int newLenght = length1.length * length2.length;
        Length result = new Length(newLenght);
        return result;
    }
}