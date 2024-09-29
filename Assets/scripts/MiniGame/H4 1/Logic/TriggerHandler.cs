using UnityEngine;
using UnityEngine.Events;

public class TriggerHandler : MonoBehaviour
{
    // 当其他 Collider 进入触发器区域时调用
    public SceneName gameName;
    public UnityEvent SuccessEvent;
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 你可以通过检查 `other` 对象来确认是否需要执行特定的操作
        if (other.CompareTag("Player"))  // 假设你希望只有标记为 "Player" 的对象触发事件
        {
            ExecuteMethod();
        }
    }

    // 你想要在触发时执行的方法
    private void ExecuteMethod()
    {
        //string gamename = gameName.ToString();
        EventHandler.CallGamePassEvent(gameName);
        
        SuccessEvent?.Invoke();
    }
}