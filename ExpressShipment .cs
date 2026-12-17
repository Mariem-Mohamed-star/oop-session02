using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class ExpressShipment: Shipment
    {
        private decimal extrafee;

        public decimal ExtraFee
        {
            get { return extrafee; }
            set { extrafee = value >=0 ? value: extrafee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal ExtraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.ExtraFee = ExtraFee;
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) +ExtraFee; }
        }
        public override string ToString()
        {
            return "Express Shipment";
        }
    }
}
