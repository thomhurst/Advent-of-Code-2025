namespace AoC;

public class Day1
{
    public int GetPassword(IEnumerable<string> lines)
    {
        var combination = new Combination();

        return lines.Count(x => combination.Turn(x) == 0);
    }
    
    private record struct Combination
    {
        private int _position;
        private int _clicks;

        public Combination()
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
        
        public static Combination operator +(Combination range, int amount)
        {
            for (var i = 0; i < amount; i++)
            {
                range._position++;
                
                if(range._position == 100)
                {
                    range._position = 0;
                }
                
                if(range._position == 0)
                {
                    range._clicks++;
                }
            }
            
            return range;
        }
        
        public static Combination operator -(Combination range, int amount)
        {
            for (var i = 0; i < amount; i++)
            {
                range._position--;
                
                if(range._position == 0)
                {
                    range._clicks++;
                }

                if(range._position == -1)
                {
                    range._position = 99;
                }
            }

            return range;
        }
        
        public static implicit operator int(Combination range) => range._position;

        public int GetClicks()
        {
            return _clicks;
        }
    }

    public int GetClicks(string[] lines)
    {
        var combination = new Combination();

        foreach (var line in lines)
        {
            combination.Turn(line);
        }

        return combination.GetClicks();
    }
}