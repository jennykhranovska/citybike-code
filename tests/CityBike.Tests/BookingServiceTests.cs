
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

    var bike = new Bike(2, "Booked", 64);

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
  [Fact]
  public void Book_LowBattery_ReturnsBatteryTooLow()
  {
    var bikes = new Mock<IBikeRepository>();
    var unlockClient = new Mock<IUnlockClient>();

    var bike = new Bike(3, "Available", 9);

    bikes.Setup(x => x.GetById(3))
         .Returns(bike);

    var service = new BookingService(
        bikes.Object,
        unlockClient.Object
    );

    var result = service.Book(3);

    Assert.Equal(BookingResult.BatteryTooLow, result);

    unlockClient.Verify(
        x => x.Unlock(It.IsAny<int>()),
        Times.Never()
    );
  }
  [Fact]
  public void Book_ValidBike_UnlocksBikeExactlyOnce()
  {
    var bikes = new Mock<IBikeRepository>();
    var unlockClient = new Mock<IUnlockClient>();

    var bike = new Bike(1, "Available", 82);

    bikes.Setup(x => x.GetById(1)).Returns(bike);
    unlockClient.Setup(x => x.Unlock(1)).Returns(true);

    var service = new BookingService(
        bikes.Object,
        unlockClient.Object
    );

    var result = service.Book(1);

    Assert.Equal(BookingResult.Unlocked, result);

    unlockClient.Verify(x => x.Unlock(1), Times.Once());
  }
  [Fact]
  public void Book_UnlockFails_ReturnsUnlockFailed()
  {
    var bikes = new Mock<IBikeRepository>();
    var unlockClient = new Mock<IUnlockClient>();

    var bike = new Bike(1, "Available", 82);

    bikes.Setup(x => x.GetById(1)).Returns(bike);
    unlockClient.Setup(x => x.Unlock(1)).Returns(false);

    var service = new BookingService(
        bikes.Object,
        unlockClient.Object
    );

    var result = service.Book(1);

    Assert.Equal(BookingResult.UnlockFailed, result);
    unlockClient.Verify(x => x.Unlock(1), Times.Once());
  }
  [Fact]
  public void Book_BatteryExactly10_ReturnsUnlocked()
  {
    var bikes = new Mock<IBikeRepository>();
    var unlockClient = new Mock<IUnlockClient>();

    var bike = new Bike(3, "Available", 10);

    bikes.Setup(x => x.GetById(3)).Returns(bike);
    unlockClient.Setup(x => x.Unlock(3)).Returns(true);

    var service = new BookingService(
        bikes.Object,
        unlockClient.Object
    );

    var result = service.Book(3);

    Assert.Equal(BookingResult.Unlocked, result);
    unlockClient.Verify(x => x.Unlock(3), Times.Once());
  }
}
