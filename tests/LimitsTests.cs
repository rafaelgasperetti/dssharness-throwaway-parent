using Throwaway.Inner;
using Xunit;

namespace Throwaway.Tests;

public sealed class LimitsTests
{
    [Theory]
    [InlineData(5, 5)]
    [InlineData(-3, 0)]
    [InlineData(12, 10)]
    public void ANumberIsKeptBetweenItsLimits(int value, int kept) => Assert.Equal(kept, Limits.Clamp(value, 0, 10));
}
