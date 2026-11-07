ausing UnityEngine;
public class RacketAI : Racket
{
    public Transform ball;
    public GameObject humanRacket;
    private Rigidbody2D _rigidbody2D;
    private float _initialSpeed;

    private void Start()
    {
        _rigidbody2D = GetComponent<Rigidbody2D>();
        _initialSpeed = moveSpeed;
    }

    protected override void Movement()
    {       
        // Exercici 1
    moveSpeed = _initialSpeed * 10f;

    Vector3 targetPosition = new Vector3(transform.position.x,ball.position.y,transform.position.z);

    transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
    
        //Exercici 2
    moveSpeed = _initialSpeed * 0.6f;

    Vector3 targetPosition = new Vector3(transform.position.x,ball.position.y,transform.position.z);

    float distance = Mathf.Abs(transform.position.y - ball.position.y);

    if (distance > 0.3f)
    {
        transform.position = Vector3.MoveTowards(transform.position,targetPosition,moveSpeed * Time.deltaTime);
    }

        //Exercici 3
    {
    float time = Time.timeSinceLevelLoad;

    float difficulty = Mathf.Clamp01(time / 90f);

    moveSpeed = Mathf.Lerp(
        _initialSpeed * 0.5f,
        _initialSpeed * 3f,
        difficulty
    );

    Vector3 targetPosition = new Vector3(
        transform.position.x,
        ball.position.y,
        transform.position.z
    );

    transform.position = Vector3.MoveTowards(
        transform.position,
        targetPosition,
        moveSpeed * Time.deltaTime
    );
    }
    }
    
}
