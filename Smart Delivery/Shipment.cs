//a)  What is the difference between Method Overloading and Method Overriding? 
// Overloading
//public void UpdateWeight(double w) { }
//public void UpdateWeight(double w, double extra) { }

// Overriding
//public virtual void PrintShipment() { }          
//public override void PrintShipment() { }

//b)  What is the difference between Static Binding and Dynamic Binding? 
//Static (early) binding: The compiler decides which method to call at compile time. It applies to overloaded methods and non-virtual methods.
//Dynamic(late) binding: The method is chosen at runtime based on the object's actual type, not the variable's declared type. It applies to virtual methods that are overridden.

//a)  What is the purpose of the sealed keyword when applied to a class?
//It prevent any other class from inheriting from it
//b)  What is the difference between a sealed class and a sealed method? 
//Sealed class: The whole class cannot be inherited.
//Sealed method: The class can still be inherited, but that specific method can no longer be overridden by classes further down the chain. A sealed method must itself be an override of a virtual method.
//c)  Can a sealed method be overridden? Why? 
//No. sealed marks that override as the final implementation in the inheritance chain, so any attempt to override it again causes a compile-time error. This protects the behavior from being changed in lower derived classes.


using System.Text;

namespace SmartDelivery
{
    public class Shipment
    {
        private string _trackingCode;

        public string TrackingCode
        {
            get => _trackingCode;
            set => _trackingCode = value.ToUpper();
        }

        public string Description { get; set; }
        public double Weight { get; protected set; }
        public double DeliveryFee { get; set; }

        // Composition: Shipment owns its address
        public DeliveryAddress Address { get; }

        public Shipment(string trackingCode, string description, double weight,
                        double deliveryFee, string street, string city)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = new DeliveryAddress(street, city);
        }

        public virtual double EstimatedCost => DeliveryFee + (Weight * 5);

        // Overloading
        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        public virtual void PrintShipment()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Tracking Code : {TrackingCode}");
            sb.AppendLine($"Description   : {Description}");
            sb.AppendLine($"Weight        : {Weight} KG");
            sb.AppendLine($"Delivery Fee  : {DeliveryFee} EGP");
            sb.Append($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine(sb.ToString());
        }
    }
}