using System;
using UnityEngine;

public class Ability
{
    public int[] Face { get; }
    public string AbilityName {  get; set; }
    public enum Type
    {
        Damage, Utility, Curse
    }
    public Type tipo {  get; set; }
    public Ability(string AbilityName, int[] Face, Type type)
    {
        this.AbilityName = AbilityName;
        this.Face = Face;
        Debug.Log(this.Face.Length);
        this.tipo= type;
    }
    public virtual void ExecuteAbility(Vector3 playerPosition, Vector3 attackDirection)
    {
        Debug.Log($"Se ha lanzado la habilidad de nombre: {this.AbilityName}" );
    }
}
