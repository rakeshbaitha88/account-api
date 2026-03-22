
namespace Account_Data.Entities
{
    public enum AttendanceStatus
    {
        Present,
        Absent,
        OnLeave
    }

    public enum OrderStatus
    {
        Pending,
        InProgress,
        Completed,
        Cancelled
    }

    public enum OrderType
    {
        DineIn,
        Takeaway,
        Delivery
    }

    public enum PaymentMethod
    {
        Cash,
        Card,
        UPI,
        Wallet
    }

    public enum PaymentStatus
    {
        Paid,
        Pending,
        Failed
    }

    public enum ReservationStatus
    {
        Pending,
        Confirmed,
        Cancelled,
        Completed
    }

    public enum TableStatus
    {
        Available,
        Occupied,
        Reserved,
        OutOfService
    }
}
