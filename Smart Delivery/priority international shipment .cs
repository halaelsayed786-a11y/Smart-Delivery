namespace SmartDelivery
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, string destinationCountry, decimal customsFee,
                                             string street, string city)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, street, city)
        {
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Fast-track customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }
}