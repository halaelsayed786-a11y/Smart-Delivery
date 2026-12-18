namespace SmartDelivery
{
    public class DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        // Aggregation
        public Driver Driver { get; set; }

        public DeliveryCenter(int capacity = 10)
        {
            _shipments = new Shipment[capacity];
            _count = 0;
        }

        public int Count => _count;

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= _shipments.Length)
                return false;

            _shipments[_count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            trackingCode = trackingCode.ToUpper();
            int found = -1;

            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i].TrackingCode != trackingCode)
                    continue;

                found = i;
                break;
            }

            if (found == -1)
                return false;

            for (int j = found; j < _count - 1; j++)
                _shipments[j] = _shipments[j + 1];

            _shipments[--_count] = null;
            return true;
        }

        // Indexer 1: by position
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Invalid shipment index.");
                return _shipments[index];
            }
            set
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Invalid shipment index.");
                _shipments[index] = value;
            }
        }

        // Indexer 2: by tracking code
        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return null;

                int i = 0;
                while (i < _count)
                {
                    if (_shipments[i].TrackingCode == trackingCode.ToUpper())
                        return _shipments[i];
                    i++;
                }
                return null;
            }
        }

        // Dynamic binding
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();

            Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "Not assigned")}");

            if (_count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
                Console.WriteLine();
                _shipments[i].PrintShipment();
            }
            Console.WriteLine();
            Console.WriteLine("==========================================");
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i] is ITrackable trackable)
                    DeliveryReport.PrintShipment(trackable);
            }
        }  }
    }