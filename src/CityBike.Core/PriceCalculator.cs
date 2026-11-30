namespace CityBike.Core;

public class PriceCalculator
{
  public decimal Calculate(int seconds)
  {
    if (seconds <= 0)
      return 0m;

    int minutes = (int)Math.Ceiling(seconds / 60.0);

    return minutes * 15m;
  }
}