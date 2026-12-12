using UnityEngine;

public class PlayerMover : MonoBehaviour
{
    private const string HorizontalAxis = "Horizontal";
    private const string VerticalAxis = "Vertical";

    [SerializeField] private float _rotationSpeed = 150f;
    [SerializeField] private float _moveSpeed = 7f;

    private Rigidbody _rigidbody;
    private float _rotationInput;
    private float _moveInput;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
        
        // Принудительно настраиваем физику через код, чтобы в инспекторе ничего не сбилось
        _rigidbody.useGravity = false;
        
        // Запрещаем падать (Y) и кувыркаться (X, Z). 
        // Вращение вокруг оси Y (A/D) оставляем свободным!
        _rigidbody.constraints = RigidbodyConstraints.FreezePositionY | 
                                 RigidbodyConstraints.FreezeRotationX | 
                                 RigidbodyConstraints.FreezeRotationZ;
    }

    private void Update()
    {
        // Считываем кнопки
        _rotationInput = Input.GetAxis(HorizontalAxis);
        _moveInput = Input.GetAxis(VerticalAxis);
    }

    private void FixedUpdate()
    {
        // 1. Поворот (A/D) через физику
        float rotationAmount = _rotationInput * _rotationSpeed * Time.fixedDeltaTime;
        Quaternion deltaRotation = Quaternion.Euler(0f, rotationAmount, 0f);
        _rigidbody.MoveRotation(_rigidbody.rotation * deltaRotation);

        // 2. Движение (W/S) через физику
        Vector3 flatForward = _rigidbody.transform.forward;
        flatForward.y = 0f; // Обнуляем наклон
        flatForward.Normalize(); 

        Vector3 moveDirection = flatForward * _moveInput;
        
        // Задаем скорость. По Y скорость 0, чтобы не взлетал.
        _rigidbody.linearVelocity = moveDirection * _moveSpeed;
    }
}