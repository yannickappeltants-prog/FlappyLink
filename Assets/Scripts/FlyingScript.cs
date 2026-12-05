using UnityEngine;

public class FlyingScript : MonoBehaviour
{
   [SerializeField] private Rigidbody2D _rbPlayer;

    void Start()
    {
        _rbPlayer = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            _rbPlayer.linearVelocityY = 2.0f;
        }
    }
}
