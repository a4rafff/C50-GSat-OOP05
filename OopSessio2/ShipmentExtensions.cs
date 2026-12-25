
namespace OopSessio2;

internal static class ShipmentExtensions
{

    public static void GetSummary(this Shipment shipment) {

        ITrackable trackable = (ITrackable)shipment;

        Console.WriteLine($"{shipment.TrackingCode} || {shipment.GetType().Name.Replace("Shipment", "")} || {shipment.Weight} || {trackable.GetTrackingStatus()}");
    }

    public static bool IsDelivered(this Shipment shipment) {


        ITrackable trackable = (ITrackable)shipment;    
        return trackable.GetTrackingStatus().Contains("Delivered");

    }

}
