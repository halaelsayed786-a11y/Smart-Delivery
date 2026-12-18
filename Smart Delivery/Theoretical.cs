/*

a) Abstraction means hiding the internal implementation details and exposing only the essential features of an object. In C# it is done with abstract classes and interfaces, which define what an object does without saying how.

b) It is a pillar of OOP because it reduces complexity, lets us program against general contracts (such as Shipment or ITrackable) instead of concrete classes, and makes code easier to extend, since new shipment types can be added without changing existing code*//*

b) Use an interface when unrelated classes must share a capability (like ITrackable), when you need to combine several contracts, or when you only need a contract with no shared code or state.

c) A class cannot inherit from multiple abstract classes, because C# has no multiple class inheritance. A class can implement multiple interfaces*/