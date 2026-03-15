// Contributor: Michael Klein
// Contributor: Dev Patel

using Unity.VisualScripting;
using UnityEngine;

/*
DeliverySession class is responsible for managing the lifecycle of the 
current delivery.  
*/
public class DeliverySession
{
    private DeliveryModel _currentDelivery;

    public void Start(DeliveryModel deliveryModel)
    {
        _currentDelivery = deliveryModel;
        _currentDelivery.Status = DeliveryStatus.IN_PROGRESS;
        _currentDelivery.DeliveryLocation.EnableZone();
    }

    public DeliveryModel Complete()
    {
        _currentDelivery.Status = DeliveryStatus.COMPLETED;
        DeliveryModel completedDelivery = _currentDelivery;
        _currentDelivery.DeliveryLocation.DisableZone();
        Clear();
        return completedDelivery;
    }

    public DeliveryModel Cancel()
    {
        _currentDelivery.Status = DeliveryStatus.CANCELLED;
        DeliveryModel cancelledDelivery = _currentDelivery;
        _currentDelivery.DeliveryLocation.DisableZone();
        Clear();
        return cancelledDelivery;
    }

    public DeliveryStatus GetStatus()
    {
        if (_currentDelivery == null)
        {
            return DeliveryStatus.NOT_STARTED;
        }
        return _currentDelivery.Status;
    }

    public DeliveryModel Get()
    {
        return _currentDelivery;
    }

    private void Clear()
    {
        _currentDelivery = null;
    }
}
