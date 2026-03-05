public interface IDeliveryItemEffect
{
    void Apply(DeliveryEffectContext context);
    void Remove(DeliveryEffectContext context);
}