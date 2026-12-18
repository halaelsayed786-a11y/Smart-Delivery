namespace SmartDelivery
{
    public sealed class CompletedShipment : Shipment, ITrackable
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }
    }
}