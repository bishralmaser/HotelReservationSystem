using System;

namespace HotelReservationSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Hotel Reservation System ===\n");

            // Test static validator
            Console.WriteLine("Testing Validator:");
            Console.WriteLine($"Room number 101 is valid: {ReservationValidator.IsValidRoomNumber(101)}");
            Console.WriteLine($"5 nights is valid: {ReservationValidator.IsValidNights(5)}");
            Console.WriteLine($"Room type 'Suite' is valid: {ReservationValidator.IsValidRoomType("Suite")}");

            // Create rooms
            Console.WriteLine("\n--- Creating Reservations ---");

            // Standard Room
            StandardRoom room1 = new StandardRoom();
            room1.RoomNumber = 101;
            room1.RoomType = "Standard";
            room1.BasePricePerNight = 120;
            room1.HasBreakfast = true;

            // Deluxe Room
            DeluxeRoom room2 = new DeluxeRoom(true, 2);
            room2.RoomNumber = 202;
            room2.RoomType = "Deluxe";
            room2.BasePricePerNight = 250;

            // Suite Room
            SuiteRoom room3 = new SuiteRoom(3, true);
            room3.RoomNumber = 305;
            room3.RoomType = "Suite";
            room3.BasePricePerNight = 450;

            // Add to manager
            ReservationManager manager = new ReservationManager();
            manager.AddRoom(room1);
            manager.AddRoom(room2);
            manager.AddRoom(room3);
            manager.UpdateTotalCount();

            // Show all rooms (Polymorphism)
            manager.ShowAllRooms();

            // Show total revenue for 3 nights
            manager.ShowTotalRevenue(3);

            // Static properties
            Console.WriteLine($"\n📊 Total Rooms Reserved: {ReservationManager.TotalRoomsReserved}");
            Console.WriteLine($"💰 Total Revenue: ${ReservationManager.TotalRevenue}");

            // Read-only property test
            Console.WriteLine($"\n🔖 First Room Code: {room1.RoomCode}");

            // Events and Delegates test
            Console.WriteLine("\n--- Testing Price Monitor ---");

            PriceMonitor monitor = new PriceMonitor();

            monitor.OnPriceExceededThreshold += (string message) =>
            {
                Console.WriteLine($"📢 {message}");
            };

            Console.WriteLine("Checking Standard Room price (3 nights):");
            monitor.CheckRoomPrice(room1, 3);

            Console.WriteLine("Checking Suite Room price (3 nights):");
            monitor.CheckRoomPrice(room3, 3);

            // Search for room
            Console.WriteLine("\n--- Searching for Room ---");
            var found = manager.FindRoomByNumber(202);
            if (found != null)
                Console.WriteLine($"Found: {found.RoomType} {found.RoomNumber}");
            else
                Console.WriteLine("Room not found");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}