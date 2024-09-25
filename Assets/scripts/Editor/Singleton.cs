using System.Collections;
using System.Collections.Generic;
using System;

public class Singleton
{
    // 静态变量保存类的唯一实例
    private static Singleton _instance;

    // 锁对象确保线程安全
    private static readonly object _lock = new object();

    // 私有构造函数，防止类外部实例化
    private Singleton()
    {
    }

    // 公有静态方法提供唯一实例的全局访问点
    public static Singleton Instance
    {
        get
        {
            // 双重检查锁定实现线程安全的单例模式
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new Singleton();
                    }
                }
            }
            return _instance;
        }
    }

    // 示例方法
    public void DoSomething()
    {
        Console.WriteLine("单例类方法执行");
    }
}

class Program
{
    static void Main(string[] args)
    {
        // 获取单例类的实例并调用方法
        Singleton.Instance.DoSomething();
    }
}
