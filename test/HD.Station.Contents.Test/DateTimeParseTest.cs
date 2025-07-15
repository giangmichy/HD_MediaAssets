using System.Globalization;

namespace HD.Station.Contents.Test
{
    public class DateTimeParseTest
    {
        [Fact]
        public void ParseDateTimeTest()
        {
            // Arrange
            string dateTimeString = "7/14/2025 8:58:51 AM";
            DateTime expectedDateTime = new DateTime(2025, 7, 14, 8, 58, 51);
            // Act
            CultureInfo.CurrentCulture = new CultureInfo("en-US");
            Assert.True(DateTime.TryParse(dateTimeString, out DateTime parsedDateTime));
            // Assert
            Assert.Equal(expectedDateTime, parsedDateTime);
        }
    }
}
