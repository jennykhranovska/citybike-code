
using CityBike.Core;
using Moq;
using Xunit;

public class BookingServiceTests
{
  [Fact]
  public void Booking_ShouldFail_WhenBikeDoesNotExist()
  {
    var bikes = new Mock<IBikeRepository>();
    var unlockClient = new Mock<IUnlockClient>();

    bikes.Setup(x => x.GetById(1))
         .Returns((Bike?)null);

    var service = new BookingService(
        bikes.Object,
        unlockClient.Object
    );

    var result = service.Book(1);

    Assert.Equal(BookingResult.BikeNotFound, result);
  }

  [Fact]
  public void Booking_ShouldFail_WhenBikeNotAvailable()
  {
    var bikes = new Mock<IBikeRepository>();
    var unlockClient = new Mock<IUnlockClient>();

    var bike = new Bike
    {
      Id = 1,
      Status = "Booked",
      BatteryPercent = 80
    };

    bikes.Setup(x => x.GetById(1))
         .Returns(bike);

    var service = new BookingService(
        bikes.Object,
        unlockClient.Object
    );

    var result = service.Book(1);

    Assert.Equal(BookingResult.BikeNotAvailable, result);

    unlockClient.Verify(
        x => x.Unlock(It.IsAny<int>()),
        Times.Never()
    );
  }


}
