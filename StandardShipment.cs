using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class StandardShipment:Shipment
    {
        
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,DeliveryAddress destination):base( trackingCode,  description,  weight, deliveryFee,destination)
        {
        }
        public override string ToString()
        {
            return "Standard Shipment";
        }
    }
}
