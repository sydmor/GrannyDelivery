public interface IDeliveryItemEffect
{
    void Apply(DeliveryItemEffectContext context);
    void Remove(DeliveryItemEffectContext context);
}