namespace OopSessio2;

internal partial class Shipment
{

    public string TrackingStatus { get; private set; } = "Ready";

    public string GetTrackingStatus()
    {
        return $"Shipment {TrackingCode} is {TrackingStatus}.";
    }

    partial void OnTrackingStatusChanged(string newStatus);

    public void UpdateTrackingStatus(string newStatus)
    {
        if (newStatus == "Ready" ||
            newStatus == "Out For Delivery" ||
            newStatus == "Delivered")
        {
            TrackingStatus = newStatus;

            OnTrackingStatusChanged(newStatus);
        }
    }
}
