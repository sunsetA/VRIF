using UnityEngine;

[RequireComponent(typeof(Rigidbody))] // 强制要求挂载Rigidbody
public class VehicleController : MonoBehaviour
{
    [Header("车辆参数")]
    [Tooltip("最大前进力（N）")]
    public float maxDriveForce = 5000f;
    [Tooltip("转向扭矩（N·m）")]
    public float steerTorque = 200f;
    [Tooltip("刹车阻力系数")]
    public float brakeDrag = 5f;

    // 缓存组件引用
    private Rigidbody _carRigidbody;
    // 原始阻力（用于恢复）
    private float _originalDrag;

    void Awake()
    {
        // 获取刚体组件（确保车辆已挂载）
        _carRigidbody = GetComponent<Rigidbody>();
        // 记录初始阻力
        _originalDrag = _carRigidbody.drag;
    }

    // 物理逻辑必须放在FixedUpdate（固定时间步更新）
    void FixedUpdate()
    {
        // 获取输入：Vertical=油门（W/上=1，S/下=-1），Horizontal=转向（A/左=-1，D/右=1）
        //float throttleInput = Input.GetAxis("Vertical");
        //float steerInput = Input.GetAxis("Horizontal");

        // 1. 车辆驱动：沿自身forward方向施加力（物理引擎接管移动）
        DriveVehicle(1);

        // 2. 车辆转向：绕Y轴旋转（改变forward方向）
        //SteerVehicle(steerInput);
    }

    /// <summary>
    /// 驱动车辆（沿forward方向）
    /// </summary>
    /// <param name="throttle">油门输入（-1到1）</param>
    private void DriveVehicle(float throttle)
    {
        if (Mathf.Abs(throttle) > 0.1f) // 过滤输入死区
        {
            // 恢复正常阻力
            _carRigidbody.drag = _originalDrag;
            // 沿车辆自身forward方向施加力（ForceMode.Force是持续力，符合物理）
            Vector3 driveForce = transform.forward * throttle * maxDriveForce;
            _carRigidbody.AddForce(driveForce, ForceMode.Force);
        }
        else if (Input.GetKey(KeyCode.Space)) // 空格键刹车
        {
            // 增大阻力实现刹车
            _carRigidbody.drag = brakeDrag;
            // 额外：施加反向力快速减速（可选）
            _carRigidbody.AddForce(-_carRigidbody.velocity.normalized * maxDriveForce * 0.5f, ForceMode.Force);
        }
        else
        {
            // 无输入时恢复原始阻力，自然减速
            _carRigidbody.drag = _originalDrag;
        }

        Vector3 forwardVelocity = Vector3.Project(_carRigidbody.velocity, transform.forward);
        if (forwardVelocity.magnitude > 15f) // 最高速度30m/s（约108km/h）
        {
            _carRigidbody.velocity = Vector3.ClampMagnitude(forwardVelocity, 15) +
                                    Vector3.Project(_carRigidbody.velocity, transform.right);
        }
    }

    /// <summary>
    /// 车辆转向（绕Y轴旋转）
    /// </summary>
    /// <param name="steer">转向输入（-1到1）</param>
    private void SteerVehicle(float steer)
    {
        Debug.Log(_carRigidbody.velocity.magnitude);
        if (Mathf.Abs(steer) > 0.1f && _carRigidbody.velocity.magnitude > 1f) // 有速度才转向，更真实
        {
            // 绕Y轴添加扭矩，控制转向（Torque是扭矩，让刚体旋转）
            Vector3 steerTorqueVec = new Vector3(0, steer * steerTorque, 0);
            _carRigidbody.AddTorque(steerTorqueVec, ForceMode.Force);

            // 可选：限制最大转向角速度，避免转向太灵敏
            Vector3 angularVelocity = _carRigidbody.angularVelocity;
            angularVelocity.y = Mathf.Clamp(angularVelocity.y, -2f, 2f);
            _carRigidbody.angularVelocity = angularVelocity;
        }
    }
}