using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*
 * 视觉滚动图层类
 * 在界面配置背景图层的距离，精灵渲染器
 */
[SerializeField]
public class ParallaxScrollingLayer : MonoBehaviour
{
    // 0-1
    // 1代表具体很远，视觉位置相对于玩家不动
    // 0代表距离很近，视觉位置相对于玩家完全移动
    public float distance;

    public SpriteRenderer spriteRenderer;
}
