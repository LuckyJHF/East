using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SerializeField]
public class ParallaxScrollingLayer : MonoBehaviour
{
    // 0-1
    // 1代表具体很远，视觉位置相对于玩家不动
    // 0代表距离很近，视觉位置相对于玩家完全移动
    public float distance;

    public SpriteRenderer spriteRenderer;
}
