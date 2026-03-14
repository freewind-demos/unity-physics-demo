# Unity Physics Demo

## 简介

演示Unity物理系统的基本概念。

## 基本原理

Unity内置PhysX物理引擎，处理重力、碰撞、射线检测等。

## 教程

### 射线检测

```csharp
// 单条射线
if (Physics.Raycast(ray, out RaycastHit hit))
{
    Debug.Log("击中: " + hit.collider.name);
}

// 射线检测指定层
int layer = LayerMask.GetMask("Enemy");
Physics.Raycast(origin, direction, out hit, 100f, layer);
```

### 物理层级

```csharp
// 碰撞矩阵控制哪些层之间会产生碰撞
Physics.GetIgnoreLayerCollision(layer1, layer2);
```

### 物理材质

```csharp
PhysicMaterial mat = new PhysicMaterial();
mat.bounciness = 0.5f; // 弹性
mat.friction = 0.5f; // 摩擦力
collider.material = mat;
```
