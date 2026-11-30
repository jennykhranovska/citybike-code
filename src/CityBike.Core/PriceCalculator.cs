namespace CityBike.Core;

public class PriceCalculator
{
  public decimal Calculate(int seconds)
  {
    if (seconds < 0)
    {
      throw new ArgumentOutOfRangeException(nameof(seconds));
    }

    int startedMinutes = (seconds + 59) / 60;

    decimal price = 10m + startedMinutes * 2.50m;

    return Math.Min(price, 250m);
  }
}