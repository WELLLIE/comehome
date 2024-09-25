using System.Collections.Generic; // 引入以使用List
using DG.Tweening; // 引入DOTween命名空间
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
public class animatorhook : MonoBehaviour
{
    private int index = -1;
    private hook hook;
    public float moveDuration = 0.1f; // 移动的持续时间
    public List<Vector3> points; // 所有目标节点的列表
    public UnityEvent Event;
    private Sequence mysequence;
    private RectTransform rectTransform;
    private void Start()
    {
        rectTransform = GetComponent<RectTransform>(); // 获取RectTransform组件
        hook = GetComponent<hook>();
    }
    private void OnEnable()
    {
        EventHandler.hookanimator += Onhookanimator;
    }

    private void OnDisable()
    {
        EventHandler.hookanimator -= Onhookanimator;
    }

    private void Onhookanimator(Vector3 vector)
    {
        index++;
        //var Sceneposition = Camera.main.WorldToScreenPoint(vector);
        points.Add(new Vector3(vector.x, vector.y,-1));   
    }

    public void animator(int roadindex)
    {
        hook.isseleted = false;
        mysequence = DOTween.Sequence();
        foreach (Vector3 point in points)
        {
            // 在序列中添加移动到当前点的Tween
            mysequence.Append(transform.DOMove(point, moveDuration).SetEase(Ease.Linear));
        }
        //twes[0].PlayForward();
        mysequence.OnComplete(OnMoveComplete);
        mysequence.Play();
    }

    private void OnMoveComplete()
    {
        Event.Invoke();
    }
}
