namespace SmartDelivery
{
    // Sealed class: cannot be inherited
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, double weight,
                                 double deliveryFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            base.PrintShipment();
        }
    }
}