namespace SmartDelivery
{
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
                return;

            shipment.PrintShipment();
            Console.WriteLine();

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
                case CompletedShipment:
                    label = "Completed Shipment";
                    break;
                default:
                    label = shipment.GetType().Name;
                    break;
            }

            Console.WriteLine($"{label} Printed Successfully.");
        }
    }
}