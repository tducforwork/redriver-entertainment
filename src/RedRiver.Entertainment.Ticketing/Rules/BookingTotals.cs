namespace RedRiver.Entertainment.Ticketing.Rules;

public static class BookingTotals
{
    /// <summary>Tổng tiền VND; ném <see cref="OverflowException"/> thay vì tràn số.</summary>
    public static long Sum(IEnumerable<(long UnitPrice, int Quantity)> lines)
    {
        long total = 0;
        foreach ((long unitPrice, int quantity) in lines)
        {
            total = checked(total + checked(unitPrice * quantity));
        }

        return total;
    }
}
