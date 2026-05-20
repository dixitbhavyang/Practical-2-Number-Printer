Console.Write("Enter the limit: ");
string? input = Console.ReadLine();

if (!int.TryParse(input, out int limit))
{
    throw new ArgumentException("Limit must be an integer.");
}

List<string> result = PrintNumbers(limit);

foreach (var item in result)
{
    Console.WriteLine(item);
}

List<string> PrintNumbers(int limit)
{
    if (limit <= 0)
    {
        return new List<string>();
    }

    List<string> result = new List<string>();

    for (int i = 1; i <= limit; i++)
    {
        if (i % 3 == 0 && i % 5 == 0)
            result.Add("Height8");
        else if (i % 3 == 0)
            result.Add("Hei");
        else if (i % 5 == 0)
            result.Add("ght");
        else
            result.Add(i.ToString());
    }

    return result;
}