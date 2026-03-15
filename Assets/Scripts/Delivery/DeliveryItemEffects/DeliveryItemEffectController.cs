// Contributor: Michael Klein

using System.Collections.Generic;
using UnityEngine;

public class DeliveryItemEffectController
{
    private readonly List<IDeliveryItemEffect> _deliveryEffects = new();
    private readonly DeliveryItemEffectContext _context;
    private bool effectApplied = false;

    public DeliveryItemEffectController(GameObject player, DeliveryModel delivery)
    {
        _context = new DeliveryItemEffectContext(player, delivery);
    }

    public void AddDeliveryEffect(IDeliveryItemEffect effect)
    {
        _deliveryEffects.Add(effect);
    }

    public void ApplyDeliveryEffects()
    {
        if (effectApplied)
            return;

        foreach (IDeliveryItemEffect effect in _deliveryEffects)
        {
            effect.Apply(_context);
        }

        effectApplied = true;
    }

    public void RemoveDeliveryEffects()
    {
        if (!effectApplied)
            return;

        foreach (IDeliveryItemEffect effect in _deliveryEffects)
        {
            effect.Remove(_context);
        }

        effectApplied = false;
    }

    public void Clear()
    {
        RemoveDeliveryEffects();
        _deliveryEffects.Clear();

    }
}