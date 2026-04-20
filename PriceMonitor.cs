using System;

namespace HotelReservationSystem
{
    // Delegate definition
    public delegate void PriceAlertHandler(string message);

    public class PriceMonitor
    {
        private double _currentPrice;
        private const double PRICE_THRESHOLD = 500;

        // Event definition
        public event PriceAlertHandler? OnPriceExceededThreshold;

        public double CurrentPrice
        {
            get { return _currentPrice; }
            set
            {
                _currentPrice = value;

                // Check condition
                if (_currentPrice > PRICE_THRESHOLD)
                {
                    OnPriceExceededThreshold?.Invoke($"⚠️ ALERT: Room price ${_currentPrice} exceeds threshold ${PRICE_THRESHOLD}!");
                }
            }
        }

        public void CheckRoomPrice(BaseRoom room, int nights)
        {
            double price = room.CalculateTotalPrice(nights);
            CurrentPrice = price;
        }
    }
}