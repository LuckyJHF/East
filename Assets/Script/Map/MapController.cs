using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.Tilemaps;


public class MapController : MonoBehaviour
{
    // 视觉滚动控制器
    [SerializeField] private ParallaxScrollingController parallaxScrollingController;

    // 相机的transform，地图更新以相机为参照物
    [SerializeField] private Transform cameraTransform;

    // 地面TileMap
    [SerializeField] private Tilemap groundTileMap;

    // 主地图配置
    [SerializeField] private MapConfig mainMapConfig;

    // 装饰物根节点
    [SerializeField] private Transform decorationRoot;

    [SerializeField] private PlayerController playerController;

    [SerializeField] private CameraController cameraController;

    private Dictionary<int, MapChunk> mapChunkNumberToMapChunk;

    private List<int> destroyMapChunkNumberList;

    // 上一次更新时相机的x轴坐标，默认值为float.MinValue
    private float lastCameraPosX = float.MinValue;

    // 地图种子
    private int basicMapSeed;

    // 网格大小
    private Vector3 cellSize;

    public void Init(int basicMapSeed)
    {
        this.destroyMapChunkNumberList = new List<int>();
        this.mapChunkNumberToMapChunk = new Dictionary<int, MapChunk>();
        this.cellSize = GetComponentInChildren<Grid>().cellSize;
        this.basicMapSeed = basicMapSeed;

        cameraController.Init(playerController.transform);
        parallaxScrollingController.Init(cameraController.screenWidth);// parallaxScrollingController的初始化依赖于cameraController，一定要放在其后面
    }

    private void Awake()
    {
        Init(3);
    }

    private void LateUpdate()
    {
        float currentCameraPosX = cameraTransform.position.x;
        if (currentCameraPosX != lastCameraPosX)
        {
            parallaxScrollingController.updateParallaxScrollingLayer(currentCameraPosX);
            updateMapChunk(lastCameraPosX, currentCameraPosX);
            lastCameraPosX = currentCameraPosX;
        }
        CheckDestroyMapChunk();
    }

    private void CheckDestroyMapChunk()
    {
        foreach(KeyValuePair<int, MapChunk> mapChunkNumberToMapChunkPair in mapChunkNumberToMapChunk)
        {
            if(mapChunkNumberToMapChunkPair.Value.CheckAndDestroy())
            {
                destroyMapChunkNumberList.Add(mapChunkNumberToMapChunkPair.Key);
            }
        }
        foreach(int mapChunkNumber in destroyMapChunkNumberList)
        {
            mapChunkNumberToMapChunk.Remove(mapChunkNumber);
        }
        destroyMapChunkNumberList.Clear();
    }

    private void updateMapChunk(float lastCameraPosX, float currentCameraPosX)
    {
        int lastChunkNumber = (int)(lastCameraPosX / (mainMapConfig.chunkSize * cellSize.x));
        int currentChunkNumber = (int)(currentCameraPosX / (mainMapConfig.chunkSize * cellSize.x));
        if (lastChunkNumber == currentChunkNumber) return;

        // 关闭老的地图块
        DisableMapChunk(lastChunkNumber - 1);
        DisableMapChunk(lastChunkNumber);
        DisableMapChunk(lastChunkNumber + 1);
        // 启动新的地图块
        EnableMapChunk(currentChunkNumber - 1);
        EnableMapChunk(currentChunkNumber);
        EnableMapChunk(currentChunkNumber + 1);
    }

    private void EnableMapChunk(int chunkNumber)
    {
        if (chunkNumber < 0) return;
        if(mapChunkNumberToMapChunk.TryGetValue(chunkNumber, out MapChunk mapChunk))
        {
            mapChunk.SetActive(true);
        }
        else
        {
            creatMapChunk(chunkNumber);
        }
    }

    private void DisableMapChunk(int chunkNumber)
    {
        if (chunkNumber < 0) return;
        if (mapChunkNumberToMapChunk.TryGetValue(chunkNumber, out MapChunk mapChunk))
        {
            mapChunk.SetActive(false);
        }
    }

    // 生成地图块
    private void creatMapChunk(int chunkNumber)
    {
        MapChunk mapChunk = new MapChunk();
        mapChunk.InitAndCreat(groundTileMap, mainMapConfig, decorationRoot, cellSize, basicMapSeed, chunkNumber);
        mapChunkNumberToMapChunk.Add(chunkNumber, mapChunk);
    }
}