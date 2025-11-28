using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxScrollingManager : MonoBehaviour
{
    // 背景移动的参照物,此处是玩家位置
    public Transform playerTransform;
    public ParallaxScrollingLayer[] parallaxScrollingLayers;
    public float width = 40;

    void LateUpdate()
    {
        updateParallaxScrollingLayer();
    }

    /*
     * 更新视觉滚动图层
     * 当玩家移动时，图层也要移动并延长，不同图层的移动速度不一样
     */
    private void updateParallaxScrollingLayer()
    {
        float playerPosX = playerTransform.position.x;
        foreach (ParallaxScrollingLayer parallaxScrollingLayer in parallaxScrollingLayers)
        {
            // 移动图层（角色要处于屏幕中间，所以要除以2）
            float parallaxScrollingLayerPosX = playerPosX * parallaxScrollingLayer.distance - width / 2f;
            Vector3 parallaxScrollingLayerPos = parallaxScrollingLayer.transform.position;
            parallaxScrollingLayerPos.x = parallaxScrollingLayerPosX;
            parallaxScrollingLayer.transform.position = parallaxScrollingLayerPos;
            // 延长BG图层
            parallaxScrollingLayer.spriteRenderer.size = new Vector2(playerPosX + width, parallaxScrollingLayer.spriteRenderer.size.y);
        }
    }
}
