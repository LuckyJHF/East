using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*
 * 视觉滚动图层控制器类
 * 提供更新视觉滚动图层的方法
 */
public class ParallaxScrollingController : MonoBehaviour
{
    [SerializeField] public ParallaxScrollingLayer[] parallaxScrollingLayers;
    private float screenWidth;

    public void Init(float screenWidth)
    {
        this.screenWidth = screenWidth;
    }

    /*
     * 更新视觉滚动图层
     * 当参照物移动时，图层也要移动并延长，不同图层的移动速度不一样
     * 
     * referencePosX: 参照物x轴坐标，参照物一般情况下是玩家
     * 只有当玩家从出生点开始向左移动时，此时相机不会跟随玩家移动，参照物是相机
     */
    public void updateParallaxScrollingLayer(float referencePosX)
    {
        foreach (ParallaxScrollingLayer parallaxScrollingLayer in parallaxScrollingLayers)
        {
            // 移动图层（角色要处于屏幕中间，所以要除以2）
            float parallaxScrollingLayerPosX = referencePosX * parallaxScrollingLayer.distance - screenWidth / 2;
            Vector3 parallaxScrollingLayerPos = parallaxScrollingLayer.transform.position;
            parallaxScrollingLayerPos.x = parallaxScrollingLayerPosX;
            parallaxScrollingLayer.transform.position = parallaxScrollingLayerPos;
            // 延长BG图层
            parallaxScrollingLayer.spriteRenderer.size = new Vector2(referencePosX + screenWidth * 1.5f, parallaxScrollingLayer.spriteRenderer.size.y);
        }
    }
}
