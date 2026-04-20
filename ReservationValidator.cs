using System;

namespace HotelReservationSystem
{
    public static class ReservationValidator
    {
        public static bool IsValidRoomNumber(int roomNumber)
        {
            return roomNumber > 0 && roomNumber <= 500;
        }

        public static bool IsValidPrice(double price)
        {
            return price >= 0 && price <= 10000;
        }

        public static bool IsValidNights(int nights)
        {
            return nights >= 1 && nights <= 30;
        }

        public static bool IsValidRoomType(string roomType)
        {
            string[] validTypes = { "Standard", "Deluxe", "Suite" };
            return Array.Exists(validTypes, type => type.Equals(roomType, StringComparison.OrdinalIgnoreCase));
        }
    }
}