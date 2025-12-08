using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Tilemaps;

public class MapChunk
{
    // 地面TileMap
    private Tilemap groundTileMap;

    // 主地图配置
    private MapConfig mapConfig;

    // 装饰物根节点
    private Transform decorationRoot;

    // 随机种子
    private System.Random random;

    // 装饰物列表
    private List<GameObject> decorationList;

    // 网格大小
    private Vector3 cellSize;

    // 地图种子
    private int mapSeed;

    // 地图块号
    private int chunkNumber;

    private bool isActive;

    private float destroyTimer;

    public void InitAndCreat(Tilemap groundTileMap, MapConfig mapConfig, Transform decorationRoot, Vector3 cellSize, int basicMapSeed, int chunkNumber)
    {
        this.groundTileMap = groundTileMap;
        this.mapConfig = mapConfig;
        this.decorationRoot = decorationRoot;
        this.cellSize = cellSize;
        this.chunkNumber = chunkNumber;
        this.mapSeed = basicMapSeed + chunkNumber;
        this.random = new System.Random(mapSeed);
        this.decorationList = new List<GameObject>();
        this.isActive = true;

        creatMapChunkSegments();
    }

    public void Destroy()
    {
        // 销毁地面
        DestroyGround();
        // 销毁装饰物
        DestroyDecorations();

        groundTileMap = null;
        mapConfig = null;
        decorationRoot = null;
        random = null;
        decorationList = null;
    }

    /*
     * 生成地图块段
     * cellStartPosX: 地面起始位置
     * random: 随机数
     */
    private void creatMapChunkSegments()
    {
        int cellStartPosX = GetCellStartPosX();
        int currentSegmentStartPosX = cellStartPosX;
        int endPosX = cellStartPosX + mapConfig.chunkSize;
        // 一个地图块内部按段去生成，要避免一个段小于2的情况（规则瓦片会崩）
        while (currentSegmentStartPosX < endPosX)
        {
            int segmentSize = random.Next(mapConfig.chunkSegmentSizeRange.x, mapConfig.chunkSegmentSizeRange.y);
            bool isTwoFloor = random.Next(0, 2) == 0;
            int nextSegmentStartPosX = currentSegmentStartPosX + segmentSize;
            if (endPosX - nextSegmentStartPosX < 2)
            {
                segmentSize = endPosX - currentSegmentStartPosX;
                nextSegmentStartPosX = endPosX;
            }
            CreatGround(currentSegmentStartPosX, segmentSize, isTwoFloor);
            CreatDecorations(currentSegmentStartPosX, segmentSize, isTwoFloor);
            currentSegmentStartPosX = nextSegmentStartPosX;
        }
    }

    /*
     * 创建地面
     * cellStartPosX：开始坐标
     * segmentSize：段大小
     * isTwoFloor：是否是两层地面
     */
    private void CreatGround(int cellStartPosX, int segmentSize, bool isTwoFloor)
    {
        // 生成瓦片
        for (int i = 0; i < segmentSize; i++)
        {
            groundTileMap.SetTile(new Vector3Int(cellStartPosX + i, -2, 0), mapConfig.groundTile);
            if (isTwoFloor)
            {
                groundTileMap.SetTile(new Vector3Int(cellStartPosX + i, -1, 0), mapConfig.groundTile);
            }
        }
    }

    private void DestroyGround()
    {
        int cellStartPosX = GetCellStartPosX();
        for (int i = 0; i < mapConfig.chunkSize; i++)
        {
            groundTileMap.SetTile(new Vector3Int(cellStartPosX + i, -2, 0), null);
            groundTileMap.SetTile(new Vector3Int(cellStartPosX + i, -1, 0), null);
        }
    }

    private void DestroyDecorations()
    {
        for(int i = decorationList.Count - 1; i >= 0; i--)
        {
            GameObject.Destroy(decorationList[i]);
        }
        decorationList.Clear();
    }

    /*
     * 创建装饰物
     * cellStartPosX：开始坐标
     * segmentSize：段大小
     * isTwoFloor：是否是两层地面
     */
    private void CreatDecorations(int stratPosX, int segmentSize, bool isTwoFloor)
    {
        int cellPosY = isTwoFloor ? -1 : -2;
        for (int i = 0; i < segmentSize; i++)
        {
            // 多种装饰物的生成互不影响
            foreach (MapDecorationConfig mapDecorationConfig in mapConfig.mapDecorationConfigs)
            {
                bool isCreatDecoration = i % mapDecorationConfig.size == 0 && segmentSize - i >= mapDecorationConfig.size && random.NextDouble() < mapDecorationConfig.probability;
                if (isCreatDecoration)
                {
                    // 网格坐标
                    Vector3Int cellPos = new Vector3Int(stratPosX + i + mapDecorationConfig.size / 2, cellPosY);
                    Vector3 worldPos = GetWorldPos(cellPos, mapDecorationConfig.xOffsetRange);
                    GameObject prefab = mapDecorationConfig.prefabs[random.Next(mapDecorationConfig.prefabs.Count)];
                    GameObject newDecoration = GameObject.Instantiate(prefab, decorationRoot);
                    this.decorationList.Add(newDecoration);
                    newDecoration.transform.position = worldPos;
                    foreach (SpriteRenderer spriteRenderer in newDecoration.GetComponentsInChildren<Renderer>())
                    {
                        spriteRenderer.sortingLayerName = mapDecorationConfig.layerName;
                    }
                }
            }
        }
    }

    private Vector3 GetWorldPos(Vector3Int cellPos, Vector2 xOffsetRange)
    {
        float xOffsetMinValue = xOffsetRange.x;
        float xOffsetMaxValue = xOffsetRange.y;
        Vector3 worldPos = groundTileMap.GetCellCenterWorld(cellPos);
        // GetCellCenterWorld得到的坐标位于网格中心，但我们希望得到网格顶部中心，需要+cellSize.y / 2
        worldPos.y += cellSize.y / 2;
        // x轴坐标有一个随机的偏移量
        worldPos.x += (float)(random.NextDouble() * (xOffsetMaxValue - xOffsetMinValue) + xOffsetMinValue);
        return worldPos;
    }

    private int GetCellStartPosX()
    {
        return chunkNumber * mapConfig.chunkSize;
    }

    /*
     * 设置地图块激活状态
     */
    public void SetActive(bool isActive)
    {
        if(this.isActive == isActive) return;
        this.isActive = isActive;
        if(!isActive)
        {
            destroyTimer = mapConfig.destroyTime;
        }
    }

    /*
     * 检查并销毁地图块内物体
     */
    public bool CheckAndDestroy()
    {
        if (isActive) return false;
        destroyTimer -= Time.deltaTime;
        if( destroyTimer < 0)
        {
            Destroy();
            return true;
        }
        return false;
    }
}