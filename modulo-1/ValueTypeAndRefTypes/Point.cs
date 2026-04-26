namespace ValueTypeAndRefTypes;

public struct Point : IEquatable<Point>
{
    public string Name { get; set; }
    public int X { get; set; }
    public int Y { get; set; }

    public Point(string name, int x, int y)
    {
        Name = name;
        X = x;
        Y = y;
    }

    public override string ToString()
    {
        return $"({X}, {Y})";
    }

    public bool Equals(Point other)
    {
        return Name == other.Name 
            && other.X == X 
            && other.Y == Y;
    }
}
