using static System.Runtime.InteropServices.JavaScript.JSType;

namespace OOP_Session02;
class Program
{
    static void Main()
    {
        #region Q1
        //a-
        //class : refrence type ,stored in heap , allow inheritance and make paramerter less constructor only when there is no constructor 
        //struct: value type ,stored in stack , does not allow inheritance , allways make parameter less constructor
        //b-because it 's allow inheritance
        #endregion
        #region Q2
        //a-shipment
        //b-ExpressShipment
        //c-Trackingcode
        //d-because of dry principle => donot repeat your self , less code and more readable 
        #endregion
        #region practical
        Console.Write("Enter Delivery Center Name: ");
        DeliveryCenter deliveryCenter = new DeliveryCenter(Console.ReadLine());

        StandardShipment standardShipment;
        ExpressShipment expressShipment;
        InternationalShipment internationalShipment;

        string trackingCode,description;
        decimal weight=default, deliveryFee=default;
        string City, Street;
        int BuildingNumber=default;
        Console.Write("Tracking Code: ");
        trackingCode=Console.ReadLine();
        Console.Write("Description: ");
        description=Console.ReadLine();
        Console.Write("Weight: ");
        bool valid = decimal.TryParse(Console.ReadLine(), out decimal w);
        if(valid)weight = w;
        Console.Write("Delivery Fee: ");
        valid = decimal.TryParse(Console.ReadLine(), out decimal d);
        if (valid) deliveryFee = d;
        Console.Write("City: ");
        City= Console.ReadLine();
        Console.Write("Street: ");
        Street =Console.ReadLine();
        Console.Write("BuildingNumber: ");
        valid = int.TryParse(Console.ReadLine(), out int s);
        if (valid) BuildingNumber = s;
        DeliveryAddress destination=new(City,Street,BuildingNumber);
        decimal ExtraFee=default;
        Console.Write("Extra Fee: ");
        valid = decimal.TryParse(Console.ReadLine(), out decimal e);
        if (valid) ExtraFee = e;
        decimal CustomsFee=default;
        Console.Write("Customs Fee: ");
        valid = decimal.TryParse(Console.ReadLine(), out decimal f);
        if (valid) CustomsFee = f;
        string DestinationCountry;
        Console.Write("Destination Country: ");
        DestinationCountry=Console.ReadLine();
        internationalShipment = new InternationalShipment(trackingCode, description, weight, deliveryFee, destination, DestinationCountry, CustomsFee);
        expressShipment = new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, ExtraFee);
        standardShipment = new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        deliveryCenter.AddShipment(internationalShipment);
        deliveryCenter.AddShipment(expressShipment);
        deliveryCenter.AddShipment(standardShipment);
        Console.WriteLine();
        deliveryCenter.PrintAllShipments();
        Console.WriteLine();
        Console.Write("Enter tracking code to delete: ");
        string delete=Console.ReadLine();
        Shipment Valid = deliveryCenter[delete];
        if (Valid.TrackingCode != null) { deliveryCenter.RemoveShipment(Valid.TrackingCode);}
        else { Console.WriteLine("Invalid traching code."); }
        deliveryCenter.PrintAllShipments();
        #endregion

    }
}