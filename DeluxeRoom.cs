namespace HotelReservationSystem
{
    public class DeluxeRoom : BaseRoom
    {
        private bool _hasSeaView;
        private int _extraServicesCount;

        public DeluxeRoom(bool hasSeaView, int extraServicesCount)
        {
            _hasSeaView = hasSeaView;
            _extraServicesCount = extraServicesCount;
        }

        public override double CalculateDiscount()
        {
            // غرفة ديلوكس: خصم 10% للحجوزات التي تزيد عن 5 ليالٍ
            return 0.10;
        }

        public override double CalculateTotalPrice(int numberOfNights)
        {
            double discount = CalculateDiscount();
            double total = BasePricePerNight * numberOfNights;

            // تطبيق الخصم فقط إذا كانت الإقامة أكثر من 5 ليال
            if (numberOfNights > 5)
            {
                total = total - (total * discount);
            }

            // إضافة 20 دولار لكل خدمة إضافية في الليلة
            total += _extraServicesCount * 20 * numberOfNights;

            // إضافة 50 دولار لكل ليلة إذا كانت الغرفة تطل على البحر
            if (_hasSeaView)
            {
                total += 50 * numberOfNights;
            }

            return total;
        }

        public override string GetRoomDetails()
        {
            string view = _hasSeaView ? "sea view" : "city view";
            return $"Deluxe Room {RoomNumber} - ${BasePricePerNight}/night, {view}, {_extraServicesCount} services - Total: ${CalculateTotalPrice(1)}/night";
        }
    }
}