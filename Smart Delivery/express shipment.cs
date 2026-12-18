namespace SmartDelivery
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, decimal extraFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            Console.WriteLine(string.Format("Tracking Code : {0}", TrackingCode));
            Console.WriteLine(string.Format("Description   : {0}", Description));
            Console.WriteLine(string.Format("Weight        : {0} KG", Weight));
            Console.WriteLine(string.Format("Delivery Fee  : {0} EGP", DeliveryFee));
            Console.WriteLine(string.Format("Extra Fee     : {0} EGP", ExtraFee));
            Console.WriteLine(string.Format("Estimated Cost: {0} EGP", EstimatedCost));
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        // 8% of EstimatedCost
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}