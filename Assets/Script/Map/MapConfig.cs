using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(menuName = "Config/MapConfig")]
public class MapConfig : ScriptableObject
{
    public TileBase groundTile;
    // 地图块大小,一个地图块的单元格个数
    public int chunkSize = 50;
    // 段大小范围（一个地图块由多个段组成）[2,11)
    public Vector2Int chunkSegmentSizeRange = new Vector2Int(2, 11);

    public int mapStartPosX = -10;

    public float destroyTime = 5;

    public List<MapDecorationConfig> mapDecorationConfigs = new List<MapDecorationConfig>();
}

[Serializable]
public class MapDecorationConfig
{
    // 装饰物名称
    public string name;

    // 装饰物层级名称
    public string layerName;

    // 装饰物生成概率
    public float probability;

    // 装饰物大小（占几个格子）
    public int size;

    // 装饰物中心点的x轴偏移量
    public Vector2 xOffsetRange;

    // 装饰物预制体
    public List<GameObject> prefabs;
}
