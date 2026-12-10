using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ConeZombie : BucketZombie
{
    // 注意：这里绝不能声明空的 Start()/Update()！
    // 它们会"隐藏"基类 BucketZombie/NewZombie 的 Start/Update（C# 方法隐藏，非 override），
    // 导致 currentHP 永远不被初始化（=0），TakeDamage 直接 return，僵尸既无法死亡也无法移动。
    // 因此不写任何方法，直接继承基类实现。
}
