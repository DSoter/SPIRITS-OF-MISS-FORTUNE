using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class PreviewManager : MonoBehaviour
{
    [SerializeField] float PreviewDelaySeconds = 0.1f;

    [Serializable]
    public struct TilePreview
    {
        public float coordX;
        public float coordY;
        public float coordZ;
        public TypeTile typeTile;
        public int damagePoint;
    }

    [SerializeField] List<TilePreview> tilesPreviewed = new List<TilePreview>();
    public enum TypeTile
    {
        PlayerAttack, EnemyAttack, SpawnEnemy, EnemyMove, CurseAttack
    }

    public TypeTile tipoCasilla { get; set; }

    private bool canPreview;
    public bool CanPreview { get { return canPreview; } set { canPreview = value; } }

    [SerializeField] PoolingManager poolingManager;
    private List<GameObject> previewTilesInstantited = new List<GameObject>();

    public void RegisterTile(BaseDamageAbility.TileAffected tileAffected, TypeTile typeTile)
    {
        bool tileAdded = false;
        TilePreview tileAux = new TilePreview();
        switch (typeTile)
        {
            case TypeTile.PlayerAttack:
                foreach(TilePreview tile in tilesPreviewed)
                {
                    if (tile.typeTile == typeTile)
                    {
                        if (tile.coordX == tileAffected.coordX && tile.coordY == tileAffected.coordY && tile.coordZ == tileAffected.coordZ)
                        {
                            tileAux=tile;
                            tileAdded = true;
                            break;                      
                        }
                    }
                }
                if (tileAdded)
                {
                    tilesPreviewed.Remove(tileAux);
                    tileAux.damagePoint += tileAffected.damagePoint;
                    tilesPreviewed.Add(tileAux);
                }
                else
                {
                    tileAux.coordX= tileAffected.coordX;
                    tileAux.coordY = tileAffected.coordY;
                    tileAux.coordZ = tileAffected.coordZ;
                    tileAux.damagePoint = tileAffected.damagePoint;
                    tileAux.typeTile = typeTile;
                    tilesPreviewed.Add(tileAux);
                }
                return;
            case TypeTile.EnemyAttack:
                foreach (TilePreview tile in tilesPreviewed)
                {
                    if (tile.typeTile == typeTile)
                    {
                        if (tile.coordX == tileAffected.coordX && tile.coordY == tileAffected.coordY && tile.coordZ == tileAffected.coordZ)
                        {
                            tileAux = tile;
                            tileAdded = true;
                            break;
                        }
                    }
                }
                if (tileAdded)
                {
                    tilesPreviewed.Remove(tileAux);
                    tileAux.damagePoint += tileAffected.damagePoint;
                    tilesPreviewed.Add(tileAux);
                }
                else
                {
                    tileAux.coordX = tileAffected.coordX;
                    tileAux.coordY = tileAffected.coordY;
                    tileAux.coordZ = tileAffected.coordZ;
                    tileAux.damagePoint = tileAffected.damagePoint;
                    tileAux.typeTile = typeTile;
                    tilesPreviewed.Add(tileAux);
                }
                return;
            case TypeTile.SpawnEnemy:
                return;
            case TypeTile.EnemyMove:
                return;
        }
    }

    public bool WillAttack() { 
        foreach (var tile in tilesPreviewed)
        {
            if(tile.typeTile == TypeTile.PlayerAttack)
            {
                return true;
            }
        }
        return false;
    }

    public IEnumerator TimerPreviewTiles()
    {
        canPreview = true;
        yield return new WaitForSeconds(PreviewDelaySeconds);
        if (canPreview)
        {
            PreviewTiles();
        }
        Debug.Log("Pasa despues de if previe tiles");
    }

    private void PreviewTiles()
    {
        if (poolingManager == null) {
            poolingManager = FindAnyObjectByType<PoolingManager>();
        
        }
        foreach (var tile in tilesPreviewed) 
        { 
            if(tile.typeTile == TypeTile.PlayerAttack)
            {
                Vector3 position = new Vector3(tile.coordX, tile.coordY, tile.coordZ);
                GameObject instantiatedTile = poolingManager.GetPlayerAttackPreview(position);
                instantiatedTile.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = tile.damagePoint.ToString();
                previewTilesInstantited.Add(instantiatedTile);
            }
            if (tile.typeTile == TypeTile.EnemyAttack)
            {
                Vector3 position = new Vector3(tile.coordX, tile.coordY, tile.coordZ);
                GameObject instantiatedTile = poolingManager.GetEnemyAttackPreview(position);
                instantiatedTile.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = tile.damagePoint.ToString();
                previewTilesInstantited.Add(instantiatedTile);
            }
            if (tile.typeTile == TypeTile.CurseAttack)
            {
                Vector3 position = new Vector3(tile.coordX, tile.coordY, tile.coordZ);
                GameObject instantiatedTile = poolingManager.GetCurseAttackPreview(position);
                instantiatedTile.gameObject.GetComponentInChildren<TextMeshProUGUI>().text = tile.damagePoint.ToString();
                previewTilesInstantited.Add(instantiatedTile);
            }
        }
    }


    public void CleanLastPreview()
    {
        if (poolingManager == null) { 
            poolingManager = FindAnyObjectByType<PoolingManager>();
        }

        foreach (var tile in previewTilesInstantited)
        {
            if (tile == null) {
                //previewTilesInstantited.Remove(tile);
                continue;
            }
            tile.SetActive(false);
        }
        previewTilesInstantited.Clear();
        tilesPreviewed.Clear();
    }

    
}
