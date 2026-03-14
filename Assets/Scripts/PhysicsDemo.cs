using UnityEngine;

/// <summary>
/// 演示Unity物理系统的基本概念
/// 包括重力、碰撞等
/// </summary>
public class PhysicsDemo : MonoBehaviour
{
    public float pushForce = 10f;

    void Start()
    {
        // 1. 物理设置
        Physics.gravity = new Vector3(0, -9.81f, 0); // 重力

        // 2. 射线检测
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100f))
        {
            Debug.Log("射线击中: " + hit.collider.name);
        }

        // 3. 层级碰撞矩阵
        // 在Edit > Project Settings > Physics中设置

        // 4. 物理材质
        PhysicMaterial bouncy = new PhysicMaterial();
        bouncy.bounciness = 0.8f;
    }

    void Update()
    {
        // 5. 从屏幕发射射线
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                Rigidbody rb = hit.collider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    // 施加冲击力
                    rb.AddForce(ray.direction * pushForce, ForceMode.Impulse);
                }
            }
        }
    }
}
