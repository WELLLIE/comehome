using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class volumeControler : MonoBehaviour
{
    public Slider volumeSlider; // 拖动 Slider 到此字段
    public AudioSource audioSource; // 拖动你的 AudioSource 到此字段

    void Start()
    {
        // 初始化 Slider 的值为当前音量
        volumeSlider.value = audioSource.volume;

        // 添加监听器来处理滑块值的变化
        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    void OnVolumeChanged(float value)
    {
        // 设置音量为滑块的值
        audioSource.volume = value;
    }
}
