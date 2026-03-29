using UnityEngine;

namespace Asset.Scripts.Camera
{


    public class FollowPlayer : MonoBehaviour
    {

        [Header("目标设置")]
        public Transform target;        // 玩家的 Transform
        public Vector3 offset = new Vector3(0, 5, -10); // 相对玩家的偏移量

        [Header("平滑设置")]
        public float smoothTime = 0.3f; // 到达目标的大约时间（越小越快）
        private Vector3 currentVelocity = Vector3.zero;
        void LateUpdate()
        {
            // 将偏移量转换到玩家的局部空间，这样相机就会随玩家旋转而转动
            Vector3 targetPosition = target.TransformPoint(offset);

            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);

            // 平滑旋转朝向
            Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
        }
        /* void LateUpdate()
         {
             if (target == null) return;

             // 1. 计算相机应该去的目标位置
             Vector3 targetPosition = target.position + offset;

             // 2. 使用 SmoothDamp 平滑移动到该位置
             transform.position = Vector3.SmoothDamp(
                 transform.position,
                 targetPosition,
                 ref currentVelocity,
                 smoothTime
             );

             // 3. 始终盯着玩家看（可选）
             transform.LookAt(target);
         }*/

        /*   private void LateUpdate()
           {
               if (gameObject != null)
               {
                   Vector3 newPosition = new Vector3(gameObject.transform.position.x, this.transform.position.y, gameObject.transform.position.z - 0.99f);
                   this.transform.position = newPosition;
               }
           }*/


    }

}