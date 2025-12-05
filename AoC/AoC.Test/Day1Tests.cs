namespace AoC.Test;

public class Day1Tests
{
    private readonly Day1 _day1 = new();
    
    [Test]
    public async Task Part1()
    {
        var lines = await File.ReadAllLinesAsync("Day1.txt");
        
        var result = _day1.GetPassword(lines);
        
        Console.WriteLine(result);
    }
}