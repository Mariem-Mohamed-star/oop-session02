using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class Shipment
    {
       
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        public Shipment(string trackingCode)
        {
            description = "Unknown";
            weight = 1;
            DeliveryFee = 50;
            destination = new DeliveryAddress();
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                throw new ArgumentNullException("Please enter valid tracking code.");
            }
            this.trackingCode = trackingCode;

        }
        public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress deliveryAddress):this(trackingCode)
        {
           this.description= description;
            this.weight= weight;
            this.deliveryFee= deliveryFee;
            this.Destination = deliveryAddress;
        }

        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description

        {
            get { return description; }
            set
            {
                description = !String.IsNullOrWhiteSpace(value) ? value : description;
            }
        }
        public decimal Weight

        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }
        public decimal DeliveryFee

        {
            get { return deliveryFee; }
            private set { }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }
        public virtual decimal EstimatedCost
        {
            get { return deliveryFee + (weight * 5); }

        }
        public void UpdateDeliveryFee(decimal newFee)
        {
            deliveryFee = newFee > 0 ? newFee : deliveryFee;
        }
        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {trackingCode}, " +
                $"Delivery Fee: {deliveryFee}, Description: {description}, Weight: {weight}," +
                $" Destination: {destination.GetFullAddress()}, EstimatedCost: {EstimatedCost}");
        }

        }
    }
