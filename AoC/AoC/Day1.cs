namespace AoC;

public class Day1
{
    public int GetPassword(IEnumerable<string> lines)
    {
        var combination = new CombinationRange();

        return lines.Count(x => combination.Turn(x) == 0);
    }
    
    private record struct CombinationRange
    {
        private int _position;

        public CombinationRange()
        {
            _position = 50;
        }

        public int Turn(string command)
        {
            var amount = int.Parse(command[1..]);
            
            if (command[0] == 'L')
            {
                this -= amount;
            }
            else
            {
                this += amount;
            }

            return _position;
        }
        
        public static CombinationRange operator +(CombinationRange range, int amount)
        {
            range._position += amount;
            
            while (range._position >= 100)
            {
                range._position -= 100;
            }
            
            return range;
        }
        
        public static CombinationRange operator -(CombinationRange range, int amount)
        {
            range._position -= amount;
            
            while (range._position < 0)
            {
                range._position += 100;
            }
            
            return range;
        }
        
        public static implicit operator int(CombinationRange range) => range._position;
    }
}