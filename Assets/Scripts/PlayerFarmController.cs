using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerFarmController : MonoBehaviour
{
    [SerializeField] Tilemap tM_Ground;
    [SerializeField] Tilemap tM_Grass;
    [SerializeField] Tilemap tM_Forest;
    [SerializeField] TileBase tB_Ground;
    [SerializeField] TileBase tB_Grass;
    [SerializeField] TileBase tB_Forest;
    [SerializeField] PlayerMovementWithMouse player;
   
    private RecyclableInventory recyclableInventory;
   
    public TileMapManager tileMapManager;
    public List<TileBase> lstTb_Pumpkin;
    Vector2 input;
    void Start()
    {
        recyclableInventory = GameObject.Find("InventoryManager").GetComponent<RecyclableInventory>();
    }

    
    void Update()
    {
          HandleFarmAction();
            
    }
    public void HandleFarmAction()
    {
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;
        if (Input.GetMouseButtonDown(0))
        {
            Vector3Int cellPos = tM_Ground.WorldToCell(mouseWorldPos);
           
            Debug.Log(cellPos);
            TileBase currentTileBase = tM_Grass.GetTile(cellPos);
            if (currentTileBase == tB_Grass && Vector3.Distance(player.transform.position, mouseWorldPos) <= 0.5f)
            {
              
                tM_Grass.SetTile(cellPos, null);
                tileMapManager.SetStateForTilemapDetail(cellPos.x, cellPos.y, TileMapState.Ground); 
                
            }
        }

        if (Input.GetMouseButtonDown(1))
        {
            Vector3Int cellPos = tM_Ground.WorldToCell(mouseWorldPos);
            TileBase currentTileBase = tM_Grass.GetTile(cellPos);
            if (currentTileBase == null && Vector3.Distance(player.transform.position, mouseWorldPos) <= 1f)
            {
                //tM_Forest.SetTile(cellPos, tB_Forest);
                StartCoroutine(GrowPlant(cellPos, tM_Forest, lstTb_Pumpkin));
                tileMapManager.SetStateForTilemapDetail(cellPos.x, cellPos.y, TileMapState.Pumpkin);
            }

        }

        if(Input.GetKeyDown(KeyCode.M))
        {
            Vector3Int cellPos = tM_Ground.WorldToCell(mouseWorldPos);
            TileBase currentTileBase = tM_Forest.GetTile(cellPos);

            if (currentTileBase == lstTb_Pumpkin[3])
            {
                tM_Grass.SetTile(cellPos, tB_Grass);
                tM_Forest.SetTile(cellPos, null);

                // Lay item va them vao tui do
                InventoryItems itemPumpkin = new InventoryItems();
                itemPumpkin.name = ("bi do");
                itemPumpkin.description = ("bi ngon");
                recyclableInventory.AddInventoryItem(itemPumpkin);
                tileMapManager.SetStateForTilemapDetail(cellPos.x, cellPos.y, TileMapState.Grass);
            }
        }
    }

    public IEnumerator GrowPlant(Vector3Int cellPos, Tilemap tilemap, List<TileBase> lstTileBase)
    {
        int currentStage = 0;
        while(currentStage < lstTileBase.Count)
        {
            tilemap.SetTile(cellPos, lstTileBase[currentStage]);
            yield return new WaitForSeconds(5);
            currentStage++;
        }
    }
}
