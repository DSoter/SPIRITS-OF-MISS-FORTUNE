using System;
using UnityEngine;

public enum ModifierType
{
    Add, Mult
}

public class Modifier
{
    public float amount;
    public ModifierType Type
    {
        get;
        private set;
    }

    public Modifier(ModifierType type, float amount)
    {
        this.Type = type;
        this.amount = amount;
    }

    public float Apply(float number)
    {
        switch (Type)
        {
            case ModifierType.Add:
                return number + amount;

            case ModifierType.Mult:
                Debug.Log($"Modifier return {number*amount} karma");
                return number * amount;

            default:
                throw new ArgumentOutOfRangeException(nameof(Type), Type, "Tipo de modificador no soportado.");
        }
    }
}