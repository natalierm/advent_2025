using Microsoft.Extensions.Logging;

class AdventDay1 : AdventDay
{

  private class Dial
  {
    public static int Move(int currentPosition, int movement)
    {
      currentPosition += movement;

      int result =  currentPosition % 100;
      if (result < 0)
      {
        result = 100 + result;
      }
      return result;
    }

    public static int ParseMovement(string instruction)
    {
      int multiplier = instruction[0] == 'L' ? multiplier = -1 : 1;

      int dialMovement = int.Parse(instruction.Substring(1));

      return dialMovement * multiplier;
    }
  }


  public AdventDay1(LogLevel level = LogLevel.None)
  : base(level)
  {
  }

  public override long Problem1(string filePath)
  {
    int currentValue = 50;
    int zeroCount = 0;

    _logger.LogWarning($"Opening File {filePath}");

    using (StreamReader sr = new StreamReader(filePath))
    {
      string? line;

      while ((line = sr.ReadLine()) != null)
      {

        int movement = Dial.ParseMovement(line);

        _logger.LogTrace($"line: {line}, movement: {movement}");

        currentValue = Dial.Move(currentValue, movement);

        _logger.LogTrace($"Current Value: {currentValue}");

        if (currentValue == 0)
        {
          zeroCount++;
        }
      }
    }

     return zeroCount;
  }

  public override long Problem2(string filePath)
  {
    int totalZeroPasses = 0;
    using (StreamReader sr = new StreamReader(filePath))
    {
      string? line;
      int dialPosition = 50;

      while ((line = sr.ReadLine()) != null)
      {
        int movement = Dial.ParseMovement(line);
        int numRotations = Math.Abs(movement / 100);
        int newPosition = Dial.Move(dialPosition, movement % 100);
        int zeroPasses = 0;

       if (newPosition == 0)
        {
          zeroPasses ++;
        } else if (dialPosition != 0) 
        {
          if (movement < 0)
          {
            zeroPasses += newPosition > dialPosition?1:0;
          }
          else
          {
            zeroPasses += newPosition < dialPosition?1:0;
          }
        }

        zeroPasses += numRotations;

        totalZeroPasses += zeroPasses;

        if (zeroPasses != 0) {
          _logger.LogTrace($"movement: {movement}, {dialPosition} -> {newPosition}, zeroPasses: {zeroPasses}, numRotations: {numRotations}, totalZeroPasses: {totalZeroPasses}");
        }

        dialPosition = newPosition;
        
      }
    }
    return totalZeroPasses;
  }
}


