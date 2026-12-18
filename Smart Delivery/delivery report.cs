namespace SmartDelivery
{
    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            if (shipment == null)
                return;

            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            if (shipment == null)
                return;

            string label;
            switch (shipment)
            {
                case StandardShipment:
                    label = "Standard Shipment";
                    break;
                case ExpressShipment:
                    label = "Express Shipment";
                    break;
                case InternationalShipment:
                    label = "International Shipment";
                    break;
                default:
                    label = shipment.GetType().Name;
                    break;
            }

            Console.WriteLine($"{label} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }
}