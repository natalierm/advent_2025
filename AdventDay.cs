using Microsoft.Extensions.Logging;

public class AdventDay
{

  public AdventDay(LogLevel level = LogLevel.None)
  {
    using ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
      {
          builder.AddConsole(); 
          builder.SetMinimumLevel(level); 
      });

     _logger = loggerFactory.CreateLogger<AdventDay>();
  }


  protected ILogger<AdventDay> _logger;

  public virtual long Problem1(string filePath)
  {
    return 0;
  }

  public virtual long Problem2(string filePath)
  {
    return 0;
  }
}