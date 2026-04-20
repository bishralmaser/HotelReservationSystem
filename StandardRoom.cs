namespace HotelReservationSystem
{
    public class StandardRoom : BaseRoom
    {
        private bool _hasBreakfast;

        public bool HasBreakfast
        {
            get { return _hasBreakfast; }
            set { _hasBreakfast = value; }
        }

        public override double CalculateDiscount()
        {
            // الغرفة القياسية: خصم 5% فقط
            return 0.05;
        }

        public override double CalculateTotalPrice(int numberOfNights)
        {
            double discount = CalculateDiscount();
            double total = BasePricePerNight * numberOfNights;
            double discountedTotal = total - (total * discount);

            if (_hasBreakfast)
            {
                discountedTotal += numberOfNights * 15; // 15 دولار للفطور اليومي
            }

            return discountedTotal;
        }

        public override string GetRoomDetails()
        {
            string breakfast = _hasBreakfast ? "with breakfast" : "without breakfast";
            return $"Standard Room {RoomNumber} - ${BasePricePerNight}/night, {breakfast} - Total: ${CalculateTotalPrice(1)}/night";
        }
    }
}