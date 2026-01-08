using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 0.125f;

    // Kameranýn yerden yüksekliði (Karakter zýplasa da bu deðiþmeyecek)
    public float fixedY = 0f;
    public Vector3 offset = new Vector3(0, 0, -10);

    void LateUpdate()
    {
        if (target != null)
        {
            // Y eksenini target.position.y yerine kendi belirlediðimiz fixedY yapýyoruz
            // Böylece karakter yukarý zýplasa bile kamera Y ekseninde kýpýrdamaz
            Vector3 desiredPosition = new Vector3(target.position.x + offset.x, fixedY, offset.z);

            // Yumuþak takip
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

            transform.position = smoothedPosition;
        }
    }
}