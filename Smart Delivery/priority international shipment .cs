namespace SmartDelivery
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight,
                                             double deliveryFee, string destinationCountry, double customsFee,
                                             string street, string city)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, street, city)
        {
        }

        // Sealed method: cannot be overridden again
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Fast-track customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }
}