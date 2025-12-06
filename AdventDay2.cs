using System.Numerics;
using Microsoft.Extensions.Logging;


class AdventDay2 : AdventDay
{
  private string? _filePath;

  private string? _fileContents;

  private class Range(string _lower, string _upper) {
    
    public string lower {get; } = _lower;
    public string upper {get; } = _upper;
    public long iLower;
    public long iUpper;
  };
  private List<Range> ranges;


  public AdventDay2(string filePath, LogLevel level = LogLevel.None)
  {
    using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
      {
          builder.AddConsole(); 
          builder.SetMinimumLevel(level); 
      });

     _logger = loggerFactory.CreateLogger<AdventDay2>();
     _filePath =  filePath;
     ranges = new List<Range>();

    using (StreamReader sr = new StreamReader(filePath))
    {
      _fileContents = sr.ReadLine();
      if (_fileContents != null) {
        string[] idRanges = _fileContents.Split(',');

        foreach (string idRange in idRanges)
        {
          _logger.LogTrace($"idRange: {idRange}");
          var splitRange = idRange.Split("-");
          var range = new Range(splitRange[0], splitRange[1]);
          range.iLower = long.Parse(range.lower);
          range.iUpper = long.Parse(range.upper);
          this.ranges.Add(range);
        }
      }
    }  
  }

  public override long Problem1(string filePath)
  {
    long result=0;

    foreach (Range range in this.ranges) 
    {
      _logger.LogTrace($"Lower: {range.lower}, Upper: {range.upper}");

      string firstHalfLower;
      if (range.lower.Length == 1)
      {
        firstHalfLower = "1";
      } else {
        firstHalfLower = range.lower.Substring(0, range.lower.Length / 2 );
      }
      var currentFirstHalf = long.Parse(firstHalfLower);
      var currentId  = long.Parse(currentFirstHalf.ToString() + currentFirstHalf.ToString());

      while (currentId <= range.iUpper)
      {
        if (currentId >= range.iLower)
        {
          _logger.LogTrace($"    Adding: {currentId}");
          result += currentId;
        }

        currentFirstHalf++;
        currentId  = long.Parse(currentFirstHalf.ToString() + currentFirstHalf.ToString());
      }
    }
    return result;
  }

  public override long Problem2(string filePath)
  {
    return 0;
  }

}