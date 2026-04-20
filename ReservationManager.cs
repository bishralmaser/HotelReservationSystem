using System;
using System.Collections.Generic;

namespace HotelReservationSystem
{
    public class ReservationManager
    {
        private List<BaseRoom> _rooms = new List<BaseRoom>();

        // Static property
        public static int TotalRoomsReserved { get; private set; }

        // Static property for total revenue
        public static double TotalRevenue { get; private set; }

        public void AddRoom(BaseRoom room)
        {
            _rooms.Add(room);
            Console.WriteLine($"Reserved: {room.RoomType} {room.RoomNumber}");
        }

        public void ShowAllRooms()
        {
            Console.WriteLine("\n=== All Reserved Rooms ===");
            foreach (var room in _rooms)
            {
                Console.WriteLine(room.GetRoomDetails());
            }
        }

        public void ShowTotalRevenue(int nights)
        {
            TotalRevenue = 0;
            foreach (var room in _rooms)
            {
                TotalRevenue += room.CalculateTotalPrice(nights);
            }
            TotalRoomsReserved = _rooms.Count;
            Console.WriteLine($"\n💰 Total Revenue for {nights} nights: ${TotalRevenue}");
        }

        public void UpdateTotalCount()
        {
            TotalRoomsReserved = _rooms.Count;
        }

        public BaseRoom? FindRoomByNumber(int roomNumber)
        {
            foreach (var room in _rooms)
            {
                if (room.RoomNumber == roomNumber)
                    return room;
            }
            return null;
        }
    }
}