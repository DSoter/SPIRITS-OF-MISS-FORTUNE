using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditor.Tilemaps;
using UnityEngine;

public class PreviewManager : MonoBehaviour
{
    [Serializable]
    public struct TilePreview
    {
        public int coordX;
        public int coordY;
        public int coordZ;
        public TypeTile typeTile;
        public int damagePoint;
    }

    [SerializeField] List<TilePreview> tilesPreviewed = new List<TilePreview>();
    public enum TypeTile
    {
        PlayerAttack, EnemyAttack, SpawnEnemy, EnemyMove
    }
    public TypeTile tipoCasilla { get; set; }

    private void RegisterTile(BaseDamageAbility.TileAffected tileAffected, TypeTile typeTile)
    {
        bool tileAdded = false;
        switch (typeTile)
        {
            case TypeTile.PlayerAttack:
                foreach(TilePreview tile in tilesPreviewed)
                {
                    if (tile.typeTile == typeTile)
                    {
                        if (tile.coordX == tileAffected.coordX && tile.coordY == tileAffected.coordY && tile.coordZ == tileAffected.coordZ)
                        {
                            tileAdded = true;
                            break;                      
                        }
                    }
                }
                if (tileAdded)
                {
                    //tile.damagePoint += tileAffected.damagePoint;
                }
                return;
            case TypeTile.EnemyAttack:
                return;
            case TypeTile.SpawnEnemy:
                return;
            case TypeTile.EnemyMove:
                return;
        }
    }

}
