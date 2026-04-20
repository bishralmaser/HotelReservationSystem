namespace HotelReservationSystem
{
    public interface IRoom
    {
        double CalculateTotalPrice(int numberOfNights);
        string GetRoomDetails();
    }
}