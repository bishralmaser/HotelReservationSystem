using System;

namespace HotelReservationSystem
{
    public abstract class BaseRoom : IRoom
    {
        // Private fields for encapsulation
        private int _roomNumber;
        private string _roomType = string.Empty;
        private double _basePricePerNight;

        // Properties with control
        public int RoomNumber
        {
            get { return _roomNumber; }
            set { _roomNumber = value; }
        }

        public string RoomType
        {
            get { return _roomType; }
            set { _roomType = value ?? string.Empty; }
        }

        public double BasePricePerNight
        {
            get { return _basePricePerNight; }
            set
            {
                if (value >= 0)
                    _basePricePerNight = value;
                else
                    throw new ArgumentException("Price cannot be negative");
            }
        }

        // Read-only property
        public string RoomCode
        {
            get { return $"RM-{_roomNumber}"; }
        }

        // Abstract method to be overridden
        public abstract double CalculateDiscount();

        // Interface implementation
        public abstract double CalculateTotalPrice(int numberOfNights);
        public abstract string GetRoomDetails();
    }
}