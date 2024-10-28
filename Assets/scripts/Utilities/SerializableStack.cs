using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SerializableStack
{
    [SerializeField]
    private List<string> stack = new List<string>();

    // 添加一个元素到堆栈顶部
    public void Push(string item)
    {
        stack.Add(item);
    }

    // 移除并返回堆栈顶部的元素
    public string Pop()
    {
        if (stack.Count == 0)
            return null;

        string item = stack[stack.Count - 1];
        stack.RemoveAt(stack.Count - 1);
        return item;
    }

    // 返回堆栈顶部的元素但不移除它
    public string Peek()
    {
        if (stack.Count == 0)
            return null;

        return stack[stack.Count - 1];
    }

    public int Count => stack.Count;

    // 提供堆栈元素的访问权限以便在 Inspector 中显示
    public List<string> StackElements => stack;
}
