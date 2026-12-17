using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02
{
    public class DeliveryCenter
    {
       
        static private int current = 0;
        private Shipment[] Shipments;
        private string centername;

        public string CenterName
        {
            get { return centername; }
            set { centername = value; }
        }

        public DeliveryCenter(string name)
        {
            CenterName= name;
            Shipments = new Shipment[20];
        }
        public Shipment this[int index]
        {
            get
            {
                if (index < 20 && index >= 0)
                {
                    return Shipments[index];
                }
                return default;
            }
            set
            {
                if (index < 10 && index > 1)
                {
                    Shipments[index] = value;
                }
            }
        }
        public Shipment this[string? trackingCode]
        {
            get
            {
                if (trackingCode != null)
                    foreach (var i in Shipments)
                    {
                        if (trackingCode == i.TrackingCode) return i;
                    }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (current < 10)
            {
                this.Shipments[current++] = shipment;
                Console.WriteLine("Shipment Added Successfully");
                return true;
            }
            return false;
        }

        public bool RemoveShipment(string trackingcode)
        {
         for(int i=0; i<20; i++)
         {
                if (trackingcode == Shipments[i].TrackingCode)
                {
                    Shipments[i] = null!;
                    Console.WriteLine("Shipment Removed Successfully");
                    return true; 

                }
         }
            return false;

        }

        public void PrintAllShipments()
        {
            Console.WriteLine("======================================");
            Console.WriteLine($"Delivery Center: {centername}");
            Console.WriteLine("======================================");
            for (int i = 0; i < 20 && Shipments[i]!=null; i++)
            {
                Console.WriteLine(Shipments[i].ToString());
                 Shipments[i].PrintShipment();
                Console.WriteLine("-----------------------------------------------");
            }
        }

        }
    }
