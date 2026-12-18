namespace SmartDelivery
{
    public class ExpressShipment : Shipment
    {
        public double ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, double weight,
                               double deliveryFee, double extraFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            ExtraFee = extraFee;
        }

        public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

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
    }
}