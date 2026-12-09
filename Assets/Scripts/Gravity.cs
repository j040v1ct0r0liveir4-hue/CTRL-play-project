using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class Gravity : MonoBehaviour
{
    [SerializeField] private Vector3 grv = new Vector3(0f, -9.81f, 0f);

    // Essas duas linhas precisam estar aqui e o arquivo salvo (Ctrl + S):
    public float GravityY => grv.y;
    public Vector3 VerticalVelocity { get; set; }

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (controller.isGrounded && VerticalVelocity.y < 0)
        {
            VerticalVelocity = new Vector3(0f, -2f, 0f);
        }

        VerticalVelocity += grv * Time.deltaTime;
        controller.Move(VerticalVelocity * Time.deltaTime);
    }
}
