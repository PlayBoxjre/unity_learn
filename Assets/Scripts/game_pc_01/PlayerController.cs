using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem; // Make sure to include the Input System namespace

[RequireComponent(typeof(Rigidbody))] 
public class PlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private float jumpVelocities = 5f ;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float gravityScale = 9.8f ;
    [SerializeField] public float rotationSpeed = 10f; // 转向速度，值越大转得越快


    private int moveModeIndex = 0; 

    private Rigidbody rb;
    InputAction moveAction;
    InputAction jumpAction;
    void Start()
    {
        // 3. find the action map and actions
        moveAction = InputSystem.actions.FindAction("Player/Move");
        jumpAction = InputSystem.actions.FindAction("Player/Jump");
        rb = GetComponent<Rigidbody>();
        Physics.gravity = new Vector3(0, -gravityScale, 0);
    }

    void Update()
    {
        if(moveModeIndex == 0)
        {
            this.Move01();
        }
        if (moveModeIndex == 1)
        {
            Move02();
        }
        if(moveModeIndex == 2)
        {
            Move03();
        }
        

        if (jumpAction.WasPressedThisFrame())
        {
            rb.AddForce(Vector3.up * jumpVelocities , ForceMode.Impulse);
        }
    }




    /**
     * 只实现简单的 wsad移动，后续可以添加更多功能，比如跳跃、旋转等
     * */
    private void Move01()
    {   
        // 1. 获取输入值，假设使用 WASD 键盘输入，返回一个 Vector2，其中 x 代表水平输入，y 代表垂直输入
        Vector2 moveValue2 = moveAction.ReadValue<Vector2>();
        // 2. sqrMagnitude 是 Vector2 的一个属性，表示向量的平方长度。
        // 通过比较 sqrMagnitude 与一个小的阈值（如 0.01f），可以判断输入是否足够大，以避免在输入非常小的时候进行不必要的计算或移动。
        if (moveValue2.sqrMagnitude > 0.01f)
        {
            // 3. 将 2D 输入转换为 3D 世界方向 (假设在 XZ 平面移动)
            // normalized: normalize 表示将向量调整为长度为 1 的单位向量，这样可以确保在所有方向上移动速度一致，而不会因为输入的强度不同而导致移动速度变化。
            Vector3 moveDirect = new Vector3(moveValue2.x, 0, moveValue2.y).normalized;
            // 4. 根据输入方向和移动速度来移动玩家
            this.transform.Translate(moveDirect * Time.deltaTime * moveSpeed, Space.World); 
        }
    }

    /**
   *        
   *    */
    private void Move02()
    {
        // 1. 获取输入值，假设使用 WASD 键盘输入，返回一个 Vector2，其中 x 代表水平输入，y 代表垂直输入
        Vector2 moveValue2 = moveAction.ReadValue<Vector2>();
        // 2. sqrMagnitude 是 Vector2 的一个属性，表示向量的平方长度。
        // 通过比较 sqrMagnitude 与一个小的阈值（如 0.01f），可以判断输入是否足够大，以避免在输入非常小的时候进行不必要的计算或移动。
        if (moveValue2.sqrMagnitude > 0.01f)
        {
            // 3. 将 2D 输入转换为 3D 世界方向 (假设在 XZ 平面移动)
            // normalized: normalize 表示将向量调整为长度为 1 的单位向量，这样可以确保在所有方向上移动速度一致，而不会因为输入的强度不同而导致移动速度变化。
            Vector3 moveDirect = new Vector3(moveValue2.x, 0, moveValue2.y).normalized;
            // 4. 根据输入方向和移动速度来移动玩家
            this.transform.Translate(moveDirect * Time.deltaTime * moveSpeed, Space.World);
            // --- 2. 转向逻辑 (新增) ---
            // 计算目标旋转：让角色的 Forward (Z轴) 指向移动方向
            Quaternion targetRotation = Quaternion.LookRotation(moveDirect);
            // 平滑旋转：从当前朝向 转向 目标朝向
            // 旋转速度建议设为 10f 到 20f 之间
            this.transform.rotation =  Quaternion.Slerp(this.transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private void Move03()
    {
        // 1. 获取输入值 (WASD / 摇杆)
        Vector2 moveValue2 = moveAction.ReadValue<Vector2>();

        if (moveValue2.sqrMagnitude > 0.01f)
        {
            // --- 核心步骤：获取相机参考系 ---

            // 获取相机的前方方向，但要把 Y 轴设为 0（防止朝地或者朝天走）
            Vector3 camForward = Camera.main.transform.forward;
            camForward.y = 0;
            camForward.Normalize(); // 重新归一化，确保长度为 1

            // 获取相机的右方方向
            Vector3 camRight = Camera.main.transform.right;
            camRight.y = 0;
            camRight.Normalize();

            // --- 2. 计算基于相机的移动方向 ---
            // 输入的 y (W/S) 对应相机的前后，输入的 x (A/D) 对应相机的左右
            Vector3 moveDirect = (camForward * moveValue2.y + camRight * moveValue2.x).normalized;

            // --- 3. 执行位移 ---
            // 使用 Space.World 确保位移不受角色自身当前旋转的影响
            this.transform.Translate(moveDirect * Time.deltaTime * moveSpeed, Space.World);

            // --- 4. 执行转向 (让角色面向移动方向) ---
            Quaternion targetRotation = Quaternion.LookRotation(moveDirect);
            this.transform.rotation = Quaternion.Slerp(
                this.transform.rotation,
                targetRotation,
                15f * Time.deltaTime
            );
        }
    }

    public void OnDropDownValueChange(int  index)
    {
        moveModeIndex = index;
        Debug.Log("Selected Move Mode: " + moveModeIndex);
    }
}
