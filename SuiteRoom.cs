namespace HotelReservationSystem
{
    public class SuiteRoom : BaseRoom
    {
        private int _numberOfBedrooms;
        private bool _hasPrivatePool;

        public SuiteRoom(int numberOfBedrooms, bool hasPrivatePool)
        {
            _numberOfBedrooms = numberOfBedrooms;
            _hasPrivatePool = hasPrivatePool;
        }

        public override double CalculateDiscount()
        {
            // الجناح: خصم 15% إذا كان عدد غرف النوم 3 أو أكثر
            if (_numberOfBedrooms >= 3)
                return 0.15;
            return 0.05;
        }

        public override double CalculateTotalPrice(int numberOfNights)
        {
            double discount = CalculateDiscount();
            double total = BasePricePerNight * numberOfNights;

            // تطبيق الخصم
            total = total - (total * discount);

            // إضافة 100 دولار لكل ليلة إذا كان هناك مسبح خاص
            if (_hasPrivatePool)
            {
                total += 100 * numberOfNights;
            }

            // إضافة 30 دولار لكل غرفة نوم إضافية
            total += (_numberOfBedrooms - 1) * 30 * numberOfNights;

            return total;
        }

        public override string GetRoomDetails()
        {
            string pool = _hasPrivatePool ? "with private pool" : "without pool";
            return $"Suite Room {RoomNumber} - ${BasePricePerNight}/night, {_numberOfBedrooms} bedrooms, {pool} - Total: ${CalculateTotalPrice(1)}/night";
        }
    }
}